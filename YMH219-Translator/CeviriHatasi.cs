using System;

namespace YMH219_Translator
{
    /// <summary>Hatanın türü: arayüz buna göre başlık, renk ve simge seçer.</summary>
    public enum HataTuru
    {
        /// <summary>Kullanıcının girdisi hatalı (boş metin, aynı dil, çok uzun metin).</summary>
        Girdi,
        /// <summary>İnternet yok, DNS çözülemedi, sunucuya bağlanılamadı.</summary>
        Baglanti,
        /// <summary>Servis belirlenen sürede cevap vermedi.</summary>
        ZamanAsimi,
        /// <summary>Günlük ücretsiz çeviri hakkı doldu.</summary>
        Kota,
        /// <summary>Servis isteği reddetti veya HTTP hata kodu döndü.</summary>
        Servis,
        /// <summary>Servisin cevabı beklenen JSON biçiminde değil.</summary>
        Cevap
    }

    /// <summary>
    /// Çeviri sırasında oluşan tüm hatalar bu sınıfa çevrilir. Böylece form, HttpRequestException,
    /// JsonException gibi teknik hataları tek tek bilmek zorunda kalmaz; Message her zaman
    /// kullanıcıya gösterilebilecek Türkçe bir açıklamadır. Asıl teknik hata InnerException'da saklanır.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public HataTuru Tur { get; }

        public CeviriHatasi(HataTuru tur, string mesaj, Exception icHata = null)
            : base(mesaj, icHata)
        {
            Tur = tur;
        }

        /// <summary>Mesaj kutusunun başlığı.</summary>
        public string Baslik
        {
            get
            {
                switch (Tur)
                {
                    case HataTuru.Girdi: return "Eksik veya hatalı giriş";
                    case HataTuru.Baglanti: return "Bağlantı hatası";
                    case HataTuru.ZamanAsimi: return "Zaman aşımı";
                    case HataTuru.Kota: return "Günlük sınır doldu";
                    case HataTuru.Servis: return "Servis hatası";
                    default: return "Beklenmeyen cevap";
                }
            }
        }
    }
}
