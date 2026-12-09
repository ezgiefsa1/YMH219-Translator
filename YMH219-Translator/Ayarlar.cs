using System.IO;
using System.Text.Json;

namespace YMH219_Translator
{
    /// <summary>
    /// Yerel ayar dosyası (ayarlar.json). Bu dosya .gitignore ile depoya yüklenmez.
    /// İçine e-posta yazılırsa MyMemory günlük sınırı 5.000 karakterden 50.000 karaktere çıkar.
    /// Dosya yoksa veya bozuksa varsayılan (boş) ayarlarla devam edilir; uygulama kapanmaz.
    /// </summary>
    public class Ayarlar
    {
        public const string DosyaAdi = "ayarlar.json";

        /// <summary>MyMemory'ye "de" parametresiyle gönderilen iletişim e-postası (isteğe bağlı).</summary>
        public string Eposta { get; set; } = "";

        /// <summary>Okuma sırasında bir sorun olduysa açıklaması, yoksa null.</summary>
        public string UyariMesaji { get; private set; }

        public bool EpostaVar => !string.IsNullOrWhiteSpace(Eposta);

        public static Ayarlar Yukle(string klasor)
        {
            string yol = Path.Combine(klasor, DosyaAdi);
            if (!File.Exists(yol))
            {
                return new Ayarlar();
            }

            try
            {
                Ayarlar ayarlar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol)) ?? new Ayarlar();
                ayarlar.Eposta = (ayarlar.Eposta ?? "").Trim();
                return ayarlar;
            }
            catch (JsonException)
            {
                return new Ayarlar { UyariMesaji = DosyaAdi + " okunamadı (JSON biçimi bozuk), varsayılan ayarlar kullanılıyor." };
            }
            catch (IOException ex)
            {
                return new Ayarlar { UyariMesaji = DosyaAdi + " okunamadı: " + ex.Message };
            }
        }
    }
}
