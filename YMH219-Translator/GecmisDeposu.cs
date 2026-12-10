using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace YMH219_Translator
{
    /// <summary>
    /// Çeviri geçmişini tutar. Her yeni çeviri listenin başına eklenir ve
    /// %AppData%\YMH219-Translator\gecmis.json dosyasına kaydedilir; uygulama tekrar açıldığında geri yüklenir.
    /// İstenirse geçmiş okunabilir bir .txt dosyasına da dışa aktarılır.
    /// </summary>
    public class GecmisDeposu
    {
        /// <summary>Dosya şişmesin diye en fazla bu kadar kayıt tutulur; en eskiler silinir.</summary>
        public const int AzamiKayit = 200;

        private readonly string _dosyaYolu;
        private readonly List<CeviriSonucu> _kayitlar = new List<CeviriSonucu>();

        public GecmisDeposu(string klasor)
        {
            _dosyaYolu = Path.Combine(klasor, "gecmis.json");
        }

        /// <summary>En yeni kayıt en başta.</summary>
        public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

        public string DosyaYolu => _dosyaYolu;

        public void Ekle(CeviriSonucu sonuc)
        {
            _kayitlar.Insert(0, sonuc);
            if (_kayitlar.Count > AzamiKayit)
                _kayitlar.RemoveRange(AzamiKayit, _kayitlar.Count - AzamiKayit);
        }

        public void Temizle() => _kayitlar.Clear();

        /// <summary>
        /// Kayıtlı geçmişi yükler. Dosya yoksa boş başlar. Dosya bozuksa onu ".bozuk" uzantısıyla
        /// kenara alır, boş geçmişle devam eder ve kullanıcıya gösterilecek bir uyarı döndürür.
        /// </summary>
        /// <returns>Sorun yoksa null, varsa uyarı metni.</returns>
        public string Yukle()
        {
            _kayitlar.Clear();
            if (!File.Exists(_dosyaYolu))
                return null;

            try
            {
                List<CeviriSonucu> okunan = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(_dosyaYolu));
                if (okunan != null)
                {
                    foreach (CeviriSonucu kayit in okunan)
                    {
                        if (kayit != null && !string.IsNullOrEmpty(kayit.KaynakMetin))
                            _kayitlar.Add(kayit);
                    }
                }
                return null;
            }
            catch (JsonException)
            {
                try { File.Move(_dosyaYolu, _dosyaYolu + ".bozuk", overwrite: true); }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { /* kenara alınamazsa bir sonraki kayıtta üzerine yazılır */ }
                return "Geçmiş dosyası bozuk olduğu için okunamadı; yeni bir geçmiş başlatıldı.";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return "Geçmiş dosyası okunamadı: " + ex.Message;
            }
        }

        /// <summary>Geçmişi JSON olarak kaydeder. Hata olursa IOException/UnauthorizedAccessException fırlatır.</summary>
        public void Kaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu));
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(_kayitlar, secenekler), Encoding.UTF8);
        }

        /// <summary>Geçmişi insanın okuyabileceği bir metin dosyasına yazar (Not Defteri ile açılır).</summary>
        public void MetinOlarakDisaAktar(string yol)
        {
            var sb = new StringBuilder();
            sb.AppendLine("YMH219-Translator — Çeviri Geçmişi");
            sb.AppendLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}   Kayıt sayısı: {_kayitlar.Count}");
            sb.AppendLine(new string('=', 60));

            foreach (CeviriSonucu k in _kayitlar)
            {
                sb.AppendLine();
                sb.AppendLine($"{k.Zaman:dd.MM.yyyy HH:mm:ss}   {DilListesi.AdiniBul(k.KaynakDilKodu)} → {DilListesi.AdiniBul(k.HedefDilKodu)}");
                sb.AppendLine("Metin : " + k.KaynakMetin);
                sb.AppendLine("Çeviri: " + k.CevrilenMetin);
                sb.AppendLine(new string('-', 60));
            }

            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true)); // BOM: Not Defteri Türkçe harfleri doğru gösterir
        }
    }
}
