using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class MainForm : Form
    {
        // Geçmiş dosyası ve ekran görüntüleri buraya kaydedilir: %AppData%\YMH219-Translator
        private readonly string _uygulamaKlasoru = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator");

        private CeviriServisi _servis;
        private GecmisDeposu _gecmis;
        private SesliOkuyucu _okuyucu;

        // Çeviri isteği sürerken dolu olur; İptal butonu bunu kullanır.
        private CancellationTokenSource _iptalKaynagi;

        public MainForm()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // Açılış / kapanış
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Hazır dil menüsü: iki ComboBox'a aynı listeden diller eklenir.
            cmbKaynakDil.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
            cmbHedefDil.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
            DilSec(cmbKaynakDil, "tr");
            DilSec(cmbHedefDil, "en");

            Ayarlar ayarlar = Ayarlar.Yukle(Application.StartupPath);
            _servis = new CeviriServisi(ayarlar.Eposta);

            _gecmis = new GecmisDeposu(_uygulamaKlasoru);
            string gecmisUyarisi = _gecmis.Yukle();
            GecmisListesiniYenile();

            try
            {
                _okuyucu = new SesliOkuyucu();
                _okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is PlatformNotSupportedException || ex is System.Runtime.InteropServices.COMException)
            {
                // Ses aygıtı / konuşma motoru yoksa uygulama yine çalışır, yalnızca sesli okuma kapanır.
                _okuyucu = null;
                btnSesliOku.Enabled = false;
                toolTip.SetToolTip(btnSesliOku, "Bu bilgisayarda konuşma motoru kullanılamıyor: " + ex.Message);
            }

            BaytSayaciniGuncelle();
            ArayuzuGuncelle(false);

            if (ayarlar.UyariMesaji != null)
                DurumGoster(ayarlar.UyariMesaji, Color.DarkOrange);
            else if (gecmisUyarisi != null)
                DurumGoster(gecmisUyarisi, Color.DarkOrange);
            else
                DurumGoster(ayarlar.EpostaVar
                    ? "Hazır — ayarlar.json'daki e-posta kullanılıyor (günlük sınır 50.000 karakter)"
                    : "Hazır — metni yazıp Çevir'e basın", Color.Gray);

            txtKaynak.Select();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _iptalKaynagi?.Cancel();
            _okuyucu?.Dispose();
            _servis?.Dispose();
        }

        /// <summary>Ctrl+Enter: çevir. F12: pencerenin ekran görüntüsünü PNG olarak kaydet (README için).</summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // metin kutusuna yeni satır eklenmesin
                if (btnCevir.Enabled) btnCevir.PerformClick();
            }
            else if (e.KeyCode == Keys.F12)
            {
                e.Handled = true;
                EkranGoruntusuKaydet();
            }
        }

        // ------------------------------------------------------------------
        // Çeviri
        // ------------------------------------------------------------------

        /// <summary>
        /// "async void" yalnızca olay metotlarında kullanılır. await satırında metot burada bekler ama
        /// arayüz iş parçacığı serbest kalır: pencere sürüklenebilir, yazı yazılabilir, İptal'e basılabilir.
        /// Cevap gelince kod kaldığı yerden, yine arayüz iş parçacığında devam eder.
        /// </summary>
        private async void btnCevir_Click(object sender, EventArgs e)
        {
            if (_iptalKaynagi != null) return; // zaten bir istek sürüyor

            var kaynak = cmbKaynakDil.SelectedItem as Dil;
            var hedef = cmbHedefDil.SelectedItem as Dil;
            string metin = txtKaynak.Text;

            try
            {
                // İnternete hiç gitmeden önce girdiyi kontrol et.
                CeviriServisi.GirdiyiKontrolEt(metin, kaynak, hedef);
            }
            catch (CeviriHatasi ex)
            {
                DurumGoster(ex.Message.Split('\n')[0], Color.DarkOrange);
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKaynak.Focus();
                return;
            }

            _iptalKaynagi = new CancellationTokenSource();
            ArayuzuGuncelle(true);
            DurumGoster($"Çevriliyor: {kaynak.Ad} → {hedef.Ad} ...", Color.SteelBlue);
            var kronometre = Stopwatch.StartNew();

            try
            {
                CeviriSonucu sonuc = await _servis.CevirAsync(metin, kaynak, hedef, _iptalKaynagi.Token);
                kronometre.Stop();

                SonucuGoster(sonuc);
                lblSure.Text = $"Cevap süresi: {kronometre.ElapsedMilliseconds} ms";
                GecmiseEkle(sonuc);
                DurumGoster($"Çevrildi: {kaynak.Ad} → {hedef.Ad}", Color.SeaGreen);
            }
            catch (OperationCanceledException)
            {
                DurumGoster("Çeviri iptal edildi", Color.DarkOrange);
            }
            catch (CeviriHatasi ex)
            {
                // Ağ yok, zaman aşımı, kota, bozuk JSON... Hepsi burada; uygulama kapanmaz.
                txtSonuc.Clear();
                lblEslesme.Text = "";
                lblSure.Text = "";
                DurumGoster(ex.Baslik + " — çeviri yapılamadı", Color.Firebrick);
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK,
                    ex.Tur == HataTuru.Kota ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            finally
            {
                _iptalKaynagi.Dispose();
                _iptalKaynagi = null;
                ArayuzuGuncelle(false);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            _iptalKaynagi?.Cancel();
        }

        private void SonucuGoster(CeviriSonucu sonuc)
        {
            txtSonuc.Text = sonuc.CevrilenMetin;
            lblEslesme.Text = sonuc.EslesmeOrani.HasValue
                ? $"Eşleşme oranı: %{sonuc.EslesmeOrani.Value * 100:0}"
                : "";
        }

        /// <summary>Kaynak ve hedef dili yer değiştirir; çeviri varsa onu yeni kaynak metin yapar.</summary>
        private void btnDilDegistir_Click(object sender, EventArgs e)
        {
            object eskiKaynak = cmbKaynakDil.SelectedItem;
            cmbKaynakDil.SelectedItem = cmbHedefDil.SelectedItem;
            cmbHedefDil.SelectedItem = eskiKaynak;

            if (!string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Clear();
                lblEslesme.Text = "";
                lblSure.Text = "";
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKaynak.Clear();
            txtSonuc.Clear();
            lblEslesme.Text = "";
            lblSure.Text = "";
            lstGecmis.ClearSelected();
            DurumGoster("Hazır", Color.Gray);
            txtKaynak.Focus();
        }

        private void txtKaynak_TextChanged(object sender, EventArgs e)
        {
            BaytSayaciniGuncelle();
        }

        /// <summary>Yazılan metnin kaç bayt olduğunu gösterir; sınır aşılırsa kırmızı yapar.</summary>
        private void BaytSayaciniGuncelle()
        {
            int bayt = CeviriServisi.BaytSayisi(txtKaynak.Text.Trim());
            lblKarakter.Text = $"{bayt} / {CeviriServisi.AzamiBayt} bayt";
            lblKarakter.ForeColor = bayt > CeviriServisi.AzamiBayt ? Color.Firebrick : SystemColors.ControlText;
        }

        // ------------------------------------------------------------------
        // Kopyalama ve sesli okuma
        // ------------------------------------------------------------------

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                DurumGoster("Kopyalanacak bir çeviri yok", Color.DarkOrange);
                return;
            }
            try
            {
                Clipboard.SetText(txtSonuc.Text);
                DurumGoster("Çeviri panoya kopyalandı", Color.SeaGreen);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                DurumGoster("Pano şu an başka bir uygulama tarafından kullanılıyor, tekrar deneyin", Color.DarkOrange);
            }
        }

        private void btnSesliOku_Click(object sender, EventArgs e)
        {
            if (_okuyucu == null) return;

            if (_okuyucu.Konusuyor)
            {
                _okuyucu.Durdur();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSonuc.Text))
            {
                DurumGoster("Okunacak bir çeviri yok — önce çevirin", Color.DarkOrange);
                return;
            }

            try
            {
                string uyari = _okuyucu.Oku(txtSonuc.Text, cmbHedefDil.SelectedItem as Dil);
                btnSesliOku.Text = "Durdur";
                if (uyari != null)
                    DurumGoster(uyari.Split('\n')[0], Color.DarkOrange);
                else
                    DurumGoster("Sesli okunuyor...", Color.SteelBlue);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                btnSesliOku.Text = "Sesli Oku";
                DurumGoster("Sesli okuma yapılamadı: " + ex.Message, Color.Firebrick);
            }
        }

        private void Okuyucu_OkumaBitti(object sender, EventArgs e)
        {
            // Olay başka bir iş parçacığından gelebilir; arayüze dokunmadan önce arayüz iş parçacığına geçilir.
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Okuyucu_OkumaBitti(sender, e)));
                return;
            }
            btnSesliOku.Text = "Sesli Oku";
        }

        // ------------------------------------------------------------------
        // Geçmiş
        // ------------------------------------------------------------------

        private void GecmiseEkle(CeviriSonucu sonuc)
        {
            _gecmis.Ekle(sonuc);
            GecmisListesiniYenile();
            try
            {
                _gecmis.Kaydet();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                DurumGoster("Geçmiş dosyaya kaydedilemedi: " + ex.Message, Color.DarkOrange);
            }
        }

        private void GecmisListesiniYenile()
        {
            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();
            foreach (CeviriSonucu kayit in _gecmis.Kayitlar)
                lstGecmis.Items.Add(kayit);
            lstGecmis.EndUpdate();

            lblGecmisSayi.Text = $"{_gecmis.Kayitlar.Count} kayıt";
            btnGecmisKaydet.Enabled = _gecmis.Kayitlar.Count > 0;
            btnGecmisTemizle.Enabled = _gecmis.Kayitlar.Count > 0;
        }

        /// <summary>Geçmişten bir kayda tıklanınca metin, diller ve çeviri forma geri yüklenir.</summary>
        private void lstGecmis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(lstGecmis.SelectedItem is CeviriSonucu kayit) || _iptalKaynagi != null) return;

            DilSec(cmbKaynakDil, kayit.KaynakDilKodu);
            DilSec(cmbHedefDil, kayit.HedefDilKodu);
            txtKaynak.Text = kayit.KaynakMetin;
            SonucuGoster(kayit);
            lblSure.Text = $"Geçmişten: {kayit.Zaman:dd.MM.yyyy HH:mm}";
        }

        private void btnGecmisKaydet_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Çeviri geçmişini kaydet";
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _gecmis.MetinOlarakDisaAktar(dialog.FileName);
                    DurumGoster($"Geçmiş kaydedildi: {Path.GetFileName(dialog.FileName)} ({_gecmis.Kayitlar.Count} kayıt)", Color.SeaGreen);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    DurumGoster("Geçmiş kaydedilemedi", Color.Firebrick);
                    MessageBox.Show(this, "Dosya kaydedilemedi:\n" + ex.Message, "Kaydetme hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGecmisTemizle_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(this, $"{_gecmis.Kayitlar.Count} kayıtlık çeviri geçmişi silinsin mi?",
                "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            _gecmis.Temizle();
            GecmisListesiniYenile();
            try
            {
                _gecmis.Kaydet();
                DurumGoster("Geçmiş temizlendi", Color.Gray);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                DurumGoster("Geçmiş dosyası güncellenemedi: " + ex.Message, Color.DarkOrange);
            }
        }

        // ------------------------------------------------------------------
        // Yardımcılar
        // ------------------------------------------------------------------

        private static void DilSec(ComboBox kutu, string kod)
        {
            Dil dil = DilListesi.KoddanBul(kod);
            if (dil != null) kutu.SelectedItem = dil;
        }

        /// <summary>İstek sürerken çeviri butonlarını kapatır, İptal'i ve ilerleme çubuğunu açar.</summary>
        private void ArayuzuGuncelle(bool istekSuruyor)
        {
            btnCevir.Enabled = !istekSuruyor;
            btnIptal.Enabled = istekSuruyor;
            btnDilDegistir.Enabled = !istekSuruyor;
            cmbKaynakDil.Enabled = !istekSuruyor;
            cmbHedefDil.Enabled = !istekSuruyor;
            lstGecmis.Enabled = !istekSuruyor;
            pbIstek.Visible = istekSuruyor;
        }

        /// <summary>Üstteki renkli şeride durum yazar (gri: hazır, mavi: sürüyor, yeşil: başarılı, turuncu: uyarı, kırmızı: hata).</summary>
        private void DurumGoster(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            pnlDurum.BackColor = renk;
        }

        private void EkranGoruntusuKaydet()
        {
            try
            {
                string klasor = Path.Combine(_uygulamaKlasoru, "EkranGoruntuleri");
                Directory.CreateDirectory(klasor);
                string dosya = Path.Combine(klasor, $"ekran_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                using (var bmp = new Bitmap(Width, Height))
                {
                    DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                    bmp.Save(dosya, System.Drawing.Imaging.ImageFormat.Png);
                }
                DurumGoster("Ekran görüntüsü kaydedildi: " + dosya, Color.SeaGreen);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Runtime.InteropServices.ExternalException)
            {
                DurumGoster("Ekran görüntüsü kaydedilemedi: " + ex.Message, Color.Firebrick);
            }
        }
    }
}
