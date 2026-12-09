using System;

namespace YMH219_Translator
{
    /// <summary>
    /// Tek bir çevirinin sonucu. Hem ekranda gösterilir hem de geçmiş dosyasına (JSON) kaydedilir.
    /// JSON'a yazılabilmesi için özellikler public get/set ve parametresiz yapıcı vardır.
    /// </summary>
    public class CeviriSonucu
    {
        public string KaynakMetin { get; set; }
        public string CevrilenMetin { get; set; }
        public string KaynakDilKodu { get; set; }
        public string HedefDilKodu { get; set; }

        /// <summary>Servisin verdiği eşleşme oranı (0-1). Servis göndermezse null.</summary>
        public double? EslesmeOrani { get; set; }

        public DateTime Zaman { get; set; }

        public CeviriSonucu() { }

        public CeviriSonucu(string kaynakMetin, string cevrilenMetin, string kaynakDilKodu, string hedefDilKodu, double? eslesmeOrani)
        {
            KaynakMetin = kaynakMetin;
            CevrilenMetin = cevrilenMetin;
            KaynakDilKodu = kaynakDilKodu;
            HedefDilKodu = hedefDilKodu;
            EslesmeOrani = eslesmeOrani;
            Zaman = DateTime.Now;
        }

        /// <summary>Geçmiş listesinde görünen kısa satır.</summary>
        public override string ToString() =>
            $"[{Zaman:dd.MM HH:mm}] {KaynakDilKodu} → {HedefDilKodu}: {Kisalt(KaynakMetin, 35)}";

        private static string Kisalt(string metin, int uzunluk)
        {
            string tekSatir = (metin ?? "").Replace("\r", " ").Replace("\n", " ");
            return tekSatir.Length <= uzunluk ? tekSatir : tekSatir.Substring(0, uzunluk) + "…";
        }
    }
}
