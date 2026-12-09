using System.Text.Json.Serialization;

namespace YMH219_Translator
{
    // MyMemory servisinin döndürdüğü JSON'un C# karşılığı. Örnek cevap:
    // {
    //   "responseData": { "translatedText": "Hello world", "match": 0.98 },
    //   "responseStatus": 200,
    //   "responseDetails": "",
    //   "quotaFinished": false
    // }
    // JsonPropertyName ile JSON'daki alan adı C# özelliğine bağlanır.
    // Servis bazı hata cevaplarında sayıları metin olarak ("403") gönderebildiği için
    // AllowReadingFromString ile her iki biçim de okunur.

    /// <summary>MyMemory /get cevabının tamamı.</summary>
    internal class MyMemoryCevabi
    {
        [JsonPropertyName("responseData")]
        public MyMemoryVeri ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int? ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string ResponseDetails { get; set; }

        [JsonPropertyName("quotaFinished")]
        public bool? QuotaFinished { get; set; }
    }

    /// <summary>Cevabın "responseData" kısmı: çeviri metni ve eşleşme oranı.</summary>
    internal class MyMemoryVeri
    {
        [JsonPropertyName("translatedText")]
        public string TranslatedText { get; set; }

        /// <summary>0 ile 1 arası; çevirinin hafızadaki kayıtlarla ne kadar eşleştiği.</summary>
        [JsonPropertyName("match")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public double? Match { get; set; }
    }
}
