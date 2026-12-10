using System;
using System.Linq;
using System.Speech.Synthesis;

namespace YMH219_Translator
{
    /// <summary>
    /// Çevrilen metni Windows'un konuşma motoruyla (System.Speech) sesli okur.
    /// Hedef dile ait bir ses yüklüyse onu seçer; yoksa varsayılan sesle okur ve uyarı döndürür.
    /// </summary>
    public class SesliOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer _sentez;

        /// <summary>Okuma bittiğinde veya durdurulduğunda tetiklenir (butonun yazısını geri almak için).</summary>
        public event EventHandler OkumaBitti;

        public SesliOkuyucu()
        {
            _sentez = new SpeechSynthesizer();
            _sentez.SetOutputToDefaultAudioDevice();
            _sentez.SpeakCompleted += (s, e) => OkumaBitti?.Invoke(this, EventArgs.Empty);
        }

        public bool Konusuyor => _sentez.State == SynthesizerState.Speaking;

        /// <summary>
        /// Metni arka planda okumaya başlar (SpeakAsync arayüzü bekletmez).
        /// </summary>
        /// <returns>Dile uygun ses yoksa kullanıcıya gösterilecek uyarı, yoksa null.</returns>
        public string Oku(string metin, Dil dil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new InvalidOperationException("Okunacak bir çeviri yok.");

            _sentez.SpeakAsyncCancelAll();

            string uyari = null;
            InstalledVoice ses = DileUygunSesiBul(dil);
            if (ses != null)
            {
                _sentez.SelectVoice(ses.VoiceInfo.Name);
            }
            else
            {
                uyari = $"Bilgisayarda {dil?.Ad ?? "bu dil"} için ses paketi yüklü değil, varsayılan sesle okunuyor.\n" +
                        "(Ayarlar > Zaman ve dil > Konuşma > Ses ekle)";
            }

            _sentez.SpeakAsync(metin);
            return uyari;
        }

        public void Durdur() => _sentez.SpeakAsyncCancelAll();

        private InstalledVoice DileUygunSesiBul(Dil dil)
        {
            if (dil == null) return null;
            string anaDil = dil.Kod.Split('-')[0]; // "zh-CN" -> "zh"

            var sesler = _sentez.GetInstalledVoices().Where(v => v.Enabled).ToList();

            // Önce tam kültür (ör. en-US), yoksa aynı dilin herhangi bir sesi (ör. en-GB).
            return sesler.FirstOrDefault(v => string.Equals(v.VoiceInfo.Culture.Name, dil.KulturKodu, StringComparison.OrdinalIgnoreCase))
                ?? sesler.FirstOrDefault(v => string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, anaDil, StringComparison.OrdinalIgnoreCase));
        }

        public void Dispose()
        {
            _sentez.SpeakAsyncCancelAll();
            _sentez.Dispose();
        }
    }
}
