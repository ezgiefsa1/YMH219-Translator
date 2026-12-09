using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace YMH219_Translator
{
    /// <summary>
    /// İlk sürüm: dil seç, metni yaz, çevir. Çeviri CeviriServisi üzerinden asenkron yapılır.
    /// </summary>
    public partial class MainForm : Form
    {
        private CeviriServisi _servis;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbKaynakDil.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
            cmbHedefDil.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
            cmbKaynakDil.SelectedItem = DilListesi.KoddanBul("tr");
            cmbHedefDil.SelectedItem = DilListesi.KoddanBul("en");

            Ayarlar ayarlar = Ayarlar.Yukle(Application.StartupPath);
            _servis = new CeviriServisi(ayarlar.Eposta);
            lblDurum.Text = "Hazır";
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _servis?.Dispose();
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            var kaynak = cmbKaynakDil.SelectedItem as Dil;
            var hedef = cmbHedefDil.SelectedItem as Dil;

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor...";
            try
            {
                // await: cevap beklenirken pencere donmaz.
                CeviriSonucu sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, CancellationToken.None);
                txtSonuc.Text = sonuc.CevrilenMetin;
                lblDurum.Text = $"Çevrildi: {kaynak.Ad} → {hedef.Ad}";
            }
            catch (CeviriHatasi ex)
            {
                txtSonuc.Clear();
                lblDurum.Text = ex.Baslik;
                MessageBox.Show(this, ex.Message, ex.Baslik, MessageBoxButtons.OK,
                    ex.Tur == HataTuru.Girdi ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }
    }
}
