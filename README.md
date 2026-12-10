# YMH219-Translator — Çok Dilli Sözlük ve Çeviri (API)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Kullanıcının yazdığı metin, **MyMemory** çeviri web servisine (API) `HttpClient` ile gönderilir. Servisten dönen **JSON** cevabı `System.Text.Json` ile çözülür ve seçilen dile çevrilmiş metin arayüzde gösterilir. İstek **asenkron** (`async/await`) atıldığı için çeviri sürerken pencere donmaz. İnternet yoksa veya servis hata verirse uygulama kapanmaz, kullanıcıya anlaşılır bir mesaj gösterilir.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Net.Http.HttpClient` — web API çağrısı (.NET'in içinde, ayrı paket gerekmez)
- `System.Text.Json` — JSON cevabını C# nesnesine çevirme (.NET'in içinde)
- `async` / `await`, `Task`, `CancellationToken` — arayüzü bloklamadan istek atma ve isteği iptal etme
- [`System.Speech`](https://www.nuget.org/packages/System.Speech) 10.0.16 — çevrilen metni sesli okutma (Windows konuşma motoru)

## Kullanılan API: MyMemory (anahtarsız)

| Bilgi | Değer |
|---|---|
| Servis | [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) |
| Adres | `GET https://api.mymemory.translated.net/get?q=<metin>&langpair=<kaynak>\|<hedef>` |
| API anahtarı | **Gerekmez** (ücretsiz). Bu yüzden kaynak kodda gizlenecek bir anahtar yoktur |
| Sınırlar | Tek istekte en fazla **500 bayt** metin; günde **5.000 karakter**. `ayarlar.json` dosyasına e-posta yazılırsa günde 50.000 karakter |
| Cevaptan kullanılan alanlar | `responseData.translatedText` (çeviri), `responseData.match` (eşleşme oranı), `responseStatus`, `responseDetails`, `quotaFinished` |

Örnek cevap:

```json
{
  "responseData": { "translatedText": "Good morning", "match": 0.99 },
  "responseStatus": 200,
  "responseDetails": "",
  "quotaFinished": false
}
```

**Neden MyMemory?** Kayıt veya anahtar gerektirmediği için proje başka bir bilgisayarda klonlanıp hemen çalıştırılabilir; repoya yanlışlıkla gizli anahtar yükleme riski de olmaz.

**Yerel ayar dosyası (isteğe bağlı):** `YMH219-Translator/ayarlar.ornek.json` dosyasını aynı klasöre `ayarlar.json` adıyla kopyalayıp içine e-posta yazılabilir. `ayarlar.json` **`.gitignore` ile depoya yüklenmez**. Föydeki "anahtarı repoya yüklemeyin" kuralı, anahtar gerektiren bir servise geçilse de bu dosyayla karşılanır.

## Proje Yapısı

| Sınıf | Görevi |
|---|---|
| `MainForm` | Arayüz. Butonları servis sınıflarına bağlar; çeviriyi `await` ile bekler, hataları yakalayıp kullanıcıya gösterir |
| `CeviriServisi` | **Çeviri işinin kapsüllendiği servis sınıfı.** Girdiyi kontrol eder, istek adresini kurar, `HttpClient` ile isteği atar, JSON'u çözer, teknik hataları `CeviriHatasi`'na çevirir |
| `MyMemoryCevabi` / `MyMemoryVeri` | Servisin JSON cevabının C# karşılığı (`[JsonPropertyName]` ile eşlenir) |
| `CeviriSonucu` | Tek bir çevirinin sonucu: metin, çeviri, diller, eşleşme oranı, zaman |
| `CeviriHatasi` + `HataTuru` | Kullanıcıya gösterilecek Türkçe mesajı ve hatanın türünü (Girdi, Bağlantı, Zaman aşımı, Kota, Servis, Cevap) taşıyan özel istisna sınıfı |
| `Dil` / `DilListesi` | Hazır dil menüsü (14 dil): API kodu, ekranda görünen ad, sesli okuma kültürü |
| `GecmisDeposu` | Çeviri geçmişini `%AppData%\YMH219-Translator\gecmis.json` dosyasında saklar, açılışta geri yükler, `.txt` olarak dışa aktarır |
| `SesliOkuyucu` | `SpeechSynthesizer` ile çeviriyi hedef dile uygun sesle okur |
| `Ayarlar` | İsteğe bağlı `ayarlar.json` dosyasını okur |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `YMH219-Translator.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 SDK gerekir; Visual Studio 2026 ile birlikte gelir).
3. Visual Studio NuGet paketini (`System.Speech`) otomatik indirir. İndirmezse *Solution Explorer'da çözüme sağ tık > Restore NuGet Packages*.
4. **F5** ile çalıştırın. Çeviri için **internet bağlantısı gerekir**.
5. (İsteğe bağlı) Günlük sınırı artırmak için `ayarlar.ornek.json` → `ayarlar.json` kopyalayıp e-posta yazın ve projeyi yeniden derleyin.

## Kullanım

1. **Kaynak dil** ve **hedef dil** listeden seçilir (varsayılan Türkçe → İngilizce). **⇄** butonu iki dili yer değiştirir; çeviri varsa onu yeni kaynak metin yapar.
2. Metin yazılır. Sağ üstteki sayaç metnin kaç bayt olduğunu gösterir; 500'ü geçerse kırmızı olur.
3. **Çevir** (veya **Ctrl+Enter**). İstek sürerken ilerleme çubuğu döner, pencere kullanılabilir kalır; **İptal** ile istek durdurulabilir.
4. Çeviri alttaki kutuda görünür. **Kopyala** panoya alır, **Sesli Oku** hedef dilin sesiyle okur (tekrar basınca durur).
5. Her çeviri sağdaki **Çeviri Geçmişi** listesine eklenir. Bir kayda tıklayınca metin, diller ve çeviri geri yüklenir. **Geçmişi Dosyaya Kaydet** tüm geçmişi `.txt` olarak kaydeder.

## Temel Özellikler

- `HttpClient` ile web API çağrısı ve `System.Text.Json` ile JSON çözümleme
- `async/await` ile **donmayan arayüz**; istek süresince ilerleme çubuğu, **İptal** butonu (`CancellationToken`) ve cevap süresinin (ms) gösterilmesi
- Çeviri işinin **ayrı servis sınıfında** (`CeviriServisi`) kapsüllenmesi
- **Hata yönetimi:** İnternet yok / sunucuya ulaşılamıyor, 15 saniyelik zaman aşımı, günlük kota doldu, servis hata kodu, bozuk JSON, boş metin, iki dilin aynı olması, 500 baytı aşan metin. Hepsinde anlaşılır Türkçe mesaj gösterilir, uygulama kapanmaz
- Üstteki renkli **durum şeridi** (gri: Hazır, mavi: Çevriliyor, yeşil: Başarılı, turuncu: Uyarı, kırmızı: Hata)
- Servisin verdiği **eşleşme oranı**nın gösterilmesi
- **Hazır dil listesi (menü)** — 14 dil (isteğe bağlı geliştirme)
- **Çeviri geçmişi** listesi, uygulama kapanıp açılınca korunur (isteğe bağlı geliştirme)
- **Geçmişi dosyaya kaydetme** (.txt) (isteğe bağlı geliştirme)
- **Çevrilen metni sesli okutma** (isteğe bağlı geliştirme)
- **F12** ile pencerenin ekran görüntüsü `%AppData%\YMH219-Translator\EkranGoruntuleri` klasörüne kaydedilir

## Ekran Görüntüleri

### Çeviri: Türkçe metin İngilizceye çevrildi, geçmiş listesi sağda
![Çeviri](screenshots/ceviri.png)

### Bağlantı yok: servise ulaşılamadığında uygulama kapanmıyor, anlaşılır hata mesajı gösteriyor
![Bağlantı hatası](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory anahtarsız kullanımda **günde 5.000 karakter** çeviriye izin verir; sınır dolunca uygulama "Günlük sınır doldu" mesajı gösterir.
- Tek istekte en fazla **500 bayt** gönderilebilir (Türkçe harfler 2 bayt sayılır, yani yaklaşık 250–500 karakter). Daha uzun metinler parça parça çevrilmelidir.
- Dil otomatik algılanmaz; kaynak dil kullanıcı tarafından seçilmelidir.
- Çeviri kalitesi servise bağlıdır; MyMemory önce çeviri hafızasına bakar, bulamazsa makine çevirisi döndürür. Eşleşme oranı bu yüzden gösterilir.
- Sesli okuma Windows'ta yüklü seslere bağlıdır. Hedef dilin ses paketi yoksa varsayılan sesle okunur ve kullanıcı uyarılır (*Ayarlar > Zaman ve dil > Konuşma* bölümünden ses eklenebilir).
- Geçmiş en fazla 200 kayıt tutar; en eskiler silinir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ezgi Efsa Güleç
- **Öğrenci No:** 250541023
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
