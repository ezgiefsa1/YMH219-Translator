using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    /// <summary>
    /// MyMemory çeviri API'si ile konuşan servis sınıfı. Form yalnızca CevirAsync'i çağırır;
    /// adresin nasıl kurulduğu, HTTP isteği ve JSON çözümleme bu sınıfın içinde saklıdır (kapsülleme).
    /// API anahtarsız ve ücretsizdir: https://mymemory.translated.net/doc/spec.php
    /// </summary>
    public class CeviriServisi : IDisposable
    {
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        /// <summary>MyMemory tek istekte en fazla 500 bayt (UTF-8) metin kabul eder.</summary>
        public const int AzamiBayt = 500;

        /// <summary>Servis bu süre içinde cevap vermezse istek iptal edilir.</summary>
        public static readonly TimeSpan ZamanAsimi = TimeSpan.FromSeconds(15);

        // HttpClient her istekte yeniden oluşturulmaz; tek bir nesne uygulama boyunca kullanılır.
        private readonly HttpClient _http;
        private readonly string _eposta;

        public CeviriServisi(string eposta = null)
        {
            _eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
            _http = new HttpClient { Timeout = ZamanAsimi };
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        }

        /// <summary>Metnin UTF-8 olarak kaç bayt tuttuğunu verir (Türkçe harfler 2 bayttır).</summary>
        public static int BaytSayisi(string metin) => Encoding.UTF8.GetByteCount(metin ?? "");

        /// <summary>
        /// İstek atmadan önce girdiyi kontrol eder. Hatalıysa CeviriHatasi (Girdi) fırlatır.
        /// </summary>
        public static void GirdiyiKontrolEt(string metin, Dil kaynak, Dil hedef)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new CeviriHatasi(HataTuru.Girdi, "Çevrilecek bir metin yazın.");
            if (kaynak == null || hedef == null)
                throw new CeviriHatasi(HataTuru.Girdi, "Kaynak ve hedef dili seçin.");
            if (kaynak.Kod == hedef.Kod)
                throw new CeviriHatasi(HataTuru.Girdi, "Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");

            int bayt = BaytSayisi(metin.Trim());
            if (bayt > AzamiBayt)
                throw new CeviriHatasi(HataTuru.Girdi,
                    $"Metin çok uzun ({bayt} bayt). Servis tek seferde en fazla {AzamiBayt} bayt kabul ediyor.\n" +
                    "Metni kısaltın veya parça parça çevirin.");
        }

        /// <summary>
        /// Metni asenkron olarak çevirir. "await" beklerken arayüz iş parçacığı serbest kalır,
        /// bu yüzden istek sürerken pencere donmaz.
        /// </summary>
        /// <exception cref="CeviriHatasi">Girdi, ağ, servis veya JSON hatası olduğunda.</exception>
        /// <exception cref="OperationCanceledException">Kullanıcı İptal'e bastığında.</exception>
        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal)
        {
            GirdiyiKontrolEt(metin, kaynak, hedef);
            metin = metin.Trim();

            string adres = IstekAdresiOlustur(metin, kaynak, hedef);
            string json;
            HttpStatusCode durumKodu;

            try
            {
                using (HttpResponseMessage cevap = await _http.GetAsync(adres, iptal))
                {
                    durumKodu = cevap.StatusCode;
                    json = await cevap.Content.ReadAsStringAsync(iptal);
                }
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw; // Kullanıcı iptal etti: form bunu ayrıca yakalar.
            }
            catch (OperationCanceledException ex)
            {
                // İptal kullanıcıdan gelmediyse HttpClient.Timeout doldu demektir.
                throw new CeviriHatasi(HataTuru.ZamanAsimi,
                    $"Servis {ZamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi. İnternet bağlantınız yavaş olabilir, tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi(HataTuru.Baglanti,
                    "Çeviri servisine ulaşılamadı.\n\nİnternet bağlantınızı kontrol edip tekrar deneyin.\n\nAyrıntı: " + ex.Message, ex);
            }

            if (durumKodu == (HttpStatusCode)429)
                throw new CeviriHatasi(HataTuru.Kota, KotaMesaji());
            if ((int)durumKodu < 200 || (int)durumKodu > 299)
                throw new CeviriHatasi(HataTuru.Servis, $"Servis hata kodu döndürdü: HTTP {(int)durumKodu} ({durumKodu}). Biraz sonra tekrar deneyin.");

            return CevabiCoz(json, metin, kaynak, hedef);
        }

        /// <summary>
        /// Örnek: https://api.mymemory.translated.net/get?q=Merhaba&amp;langpair=tr|en
        /// Uri.EscapeDataString boşluk, Türkçe harf ve | gibi karakterleri adreste güvenli hale getirir.
        /// </summary>
        private string IstekAdresiOlustur(string metin, Dil kaynak, Dil hedef)
        {
            var adres = new StringBuilder(ApiAdresi);
            adres.Append("?q=").Append(Uri.EscapeDataString(metin));
            adres.Append("&langpair=").Append(Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod));
            if (_eposta != null)
                adres.Append("&de=").Append(Uri.EscapeDataString(_eposta));
            return adres.ToString();
        }

        /// <summary>
        /// JSON metnini MyMemoryCevabi nesnesine çevirir (System.Text.Json) ve içeriğini kontrol eder.
        /// </summary>
        internal static CeviriSonucu CevabiCoz(string json, string metin, Dil kaynak, Dil hedef)
        {
            MyMemoryCevabi cevap;
            try
            {
                cevap = JsonSerializer.Deserialize<MyMemoryCevabi>(json);
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi(HataTuru.Cevap, "Servisten gelen cevap okunamadı (JSON biçimi beklenenden farklı).", ex);
            }

            if (cevap?.ResponseData == null)
                throw new CeviriHatasi(HataTuru.Cevap, "Servisten gelen cevapta çeviri bilgisi yok.");

            string ceviri = cevap.ResponseData.TranslatedText ?? "";
            int durum = cevap.ResponseStatus ?? 200;

            // Kota dolunca servis bazen HTTP 200 ile birlikte çeviri yerine uyarı metni gönderir.
            if (cevap.QuotaFinished == true || durum == 429 ||
                ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi(HataTuru.Kota, KotaMesaji());

            if (durum != 200)
            {
                string ayrinti = string.IsNullOrWhiteSpace(cevap.ResponseDetails) ? ceviri : cevap.ResponseDetails;
                throw new CeviriHatasi(HataTuru.Servis, $"Servis isteği kabul etmedi (kod {durum}).\n\nAyrıntı: {ayrinti}");
            }

            if (string.IsNullOrWhiteSpace(ceviri))
                throw new CeviriHatasi(HataTuru.Cevap, "Servis boş bir çeviri döndürdü.");

            // Servis bazen kesme işareti gibi karakterleri &#39; biçiminde gönderir; normal karaktere çevrilir.
            ceviri = WebUtility.HtmlDecode(ceviri);

            return new CeviriSonucu(metin, ceviri, kaynak.Kod, hedef.Kod, cevap.ResponseData.Match);
        }

        private static string KotaMesaji() =>
            "Bugünkü ücretsiz çeviri hakkı doldu (anahtarsız kullanımda günde 5.000 karakter).\n\n" +
            "Yarın tekrar deneyin ya da ayarlar.json dosyasına e-posta yazarak sınırı 50.000 karaktere çıkarın.";

        public void Dispose() => _http.Dispose();
    }
}
