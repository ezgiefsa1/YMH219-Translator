using System.Collections.Generic;
using System.Linq;

namespace YMH219_Translator
{
    /// <summary>
    /// Bir dili temsil eder: API'ye gönderilen kod (ör. "tr"), ekranda görünen ad (ör. "Türkçe")
    /// ve sesli okuma için kullanılan kültür kodu (ör. "tr-TR").
    /// </summary>
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }
        public string KulturKodu { get; }

        public Dil(string kod, string ad, string kulturKodu)
        {
            Kod = kod;
            Ad = ad;
            KulturKodu = kulturKodu;
        }

        /// <summary>ComboBox ve liste bu metni gösterir.</summary>
        public override string ToString() => $"{Ad} ({Kod})";
    }

    /// <summary>
    /// Uygulamadaki hazır dil menüsü. Kullanıcı dil kodunu ezberlemek zorunda kalmaz, listeden seçer.
    /// </summary>
    public static class DilListesi
    {
        public static readonly IReadOnlyList<Dil> Diller = new List<Dil>
        {
            new Dil("tr", "Türkçe", "tr-TR"),
            new Dil("en", "İngilizce", "en-US"),
            new Dil("de", "Almanca", "de-DE"),
            new Dil("fr", "Fransızca", "fr-FR"),
            new Dil("es", "İspanyolca", "es-ES"),
            new Dil("it", "İtalyanca", "it-IT"),
            new Dil("pt", "Portekizce", "pt-PT"),
            new Dil("nl", "Felemenkçe", "nl-NL"),
            new Dil("ru", "Rusça", "ru-RU"),
            new Dil("ar", "Arapça", "ar-SA"),
            new Dil("az", "Azerbaycan Türkçesi", "az-Latn-AZ"),
            new Dil("ja", "Japonca", "ja-JP"),
            new Dil("ko", "Korece", "ko-KR"),
            new Dil("zh-CN", "Çince (Basitleştirilmiş)", "zh-CN"),
        };

        /// <summary>Koda göre dili bulur, bulamazsa null döner (ör. geçmiş dosyasındaki eski kayıtlar için).</summary>
        public static Dil KoddanBul(string kod) =>
            Diller.FirstOrDefault(d => d.Kod == kod);

        /// <summary>Koda karşılık gelen dil adını verir; listede yoksa kodun kendisini döner.</summary>
        public static string AdiniBul(string kod) => KoddanBul(kod)?.Ad ?? kod;
    }
}
