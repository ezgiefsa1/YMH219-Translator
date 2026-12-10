namespace YMH219_Translator
{
    partial class MainForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizler.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlDurum = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.grpCeviri = new System.Windows.Forms.GroupBox();
            this.lblKaynakDil = new System.Windows.Forms.Label();
            this.cmbKaynakDil = new System.Windows.Forms.ComboBox();
            this.btnDilDegistir = new System.Windows.Forms.Button();
            this.lblHedefDil = new System.Windows.Forms.Label();
            this.cmbHedefDil = new System.Windows.Forms.ComboBox();
            this.lblKaynakMetin = new System.Windows.Forms.Label();
            this.lblKarakter = new System.Windows.Forms.Label();
            this.txtKaynak = new System.Windows.Forms.TextBox();
            this.btnCevir = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.pbIstek = new System.Windows.Forms.ProgressBar();
            this.lblCeviri = new System.Windows.Forms.Label();
            this.lblEslesme = new System.Windows.Forms.Label();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.btnKopyala = new System.Windows.Forms.Button();
            this.btnSesliOku = new System.Windows.Forms.Button();
            this.lblSure = new System.Windows.Forms.Label();
            this.grpGecmis = new System.Windows.Forms.GroupBox();
            this.lstGecmis = new System.Windows.Forms.ListBox();
            this.lblGecmisSayi = new System.Windows.Forms.Label();
            this.lblGecmisIpucu = new System.Windows.Forms.Label();
            this.btnGecmisKaydet = new System.Windows.Forms.Button();
            this.btnGecmisTemizle = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlDurum.SuspendLayout();
            this.grpCeviri.SuspendLayout();
            this.grpGecmis.SuspendLayout();
            this.SuspendLayout();
            // pnlDurum
            this.pnlDurum.BackColor = System.Drawing.Color.Gray;
            this.pnlDurum.Controls.Add(this.lblDurum);
            this.pnlDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDurum.Location = new System.Drawing.Point(0, 0);
            this.pnlDurum.Name = "pnlDurum";
            this.pnlDurum.Size = new System.Drawing.Size(1100, 36);
            // lblDurum
            this.lblDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // grpCeviri
            this.grpCeviri.Controls.Add(this.lblKaynakDil);
            this.grpCeviri.Controls.Add(this.cmbKaynakDil);
            this.grpCeviri.Controls.Add(this.btnDilDegistir);
            this.grpCeviri.Controls.Add(this.lblHedefDil);
            this.grpCeviri.Controls.Add(this.cmbHedefDil);
            this.grpCeviri.Controls.Add(this.lblKaynakMetin);
            this.grpCeviri.Controls.Add(this.lblKarakter);
            this.grpCeviri.Controls.Add(this.txtKaynak);
            this.grpCeviri.Controls.Add(this.btnCevir);
            this.grpCeviri.Controls.Add(this.btnIptal);
            this.grpCeviri.Controls.Add(this.btnTemizle);
            this.grpCeviri.Controls.Add(this.pbIstek);
            this.grpCeviri.Controls.Add(this.lblCeviri);
            this.grpCeviri.Controls.Add(this.lblEslesme);
            this.grpCeviri.Controls.Add(this.txtSonuc);
            this.grpCeviri.Controls.Add(this.btnKopyala);
            this.grpCeviri.Controls.Add(this.btnSesliOku);
            this.grpCeviri.Controls.Add(this.lblSure);
            // grpCeviri
            this.grpCeviri.Location = new System.Drawing.Point(12, 48);
            this.grpCeviri.Name = "grpCeviri";
            this.grpCeviri.Size = new System.Drawing.Size(700, 572);
            this.grpCeviri.TabIndex = 0;
            this.grpCeviri.Text = "Çeviri";
            // lblKaynakDil
            this.lblKaynakDil.Location = new System.Drawing.Point(14, 28);
            this.lblKaynakDil.Name = "lblKaynakDil";
            this.lblKaynakDil.Size = new System.Drawing.Size(200, 18);
            this.lblKaynakDil.Text = "Kaynak dil:";
            // cmbKaynakDil
            this.cmbKaynakDil.Location = new System.Drawing.Point(14, 48);
            this.cmbKaynakDil.Name = "cmbKaynakDil";
            this.cmbKaynakDil.Size = new System.Drawing.Size(280, 25);
            this.cmbKaynakDil.TabIndex = 1;
            this.cmbKaynakDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.MaxDropDownItems = 15;
            // btnDilDegistir
            this.btnDilDegistir.Location = new System.Drawing.Point(306, 46);
            this.btnDilDegistir.Name = "btnDilDegistir";
            this.btnDilDegistir.Size = new System.Drawing.Size(60, 28);
            this.btnDilDegistir.TabIndex = 2;
            this.btnDilDegistir.Text = "⇄";
            this.btnDilDegistir.UseVisualStyleBackColor = true;
            this.btnDilDegistir.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDilDegistir.Click += new System.EventHandler(this.btnDilDegistir_Click);
            // lblHedefDil
            this.lblHedefDil.Location = new System.Drawing.Point(378, 28);
            this.lblHedefDil.Name = "lblHedefDil";
            this.lblHedefDil.Size = new System.Drawing.Size(200, 18);
            this.lblHedefDil.Text = "Hedef dil:";
            // cmbHedefDil
            this.cmbHedefDil.Location = new System.Drawing.Point(378, 48);
            this.cmbHedefDil.Name = "cmbHedefDil";
            this.cmbHedefDil.Size = new System.Drawing.Size(300, 25);
            this.cmbHedefDil.TabIndex = 3;
            this.cmbHedefDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHedefDil.MaxDropDownItems = 15;
            // lblKaynakMetin
            this.lblKaynakMetin.Location = new System.Drawing.Point(14, 86);
            this.lblKaynakMetin.Name = "lblKaynakMetin";
            this.lblKaynakMetin.Size = new System.Drawing.Size(300, 18);
            this.lblKaynakMetin.Text = "Çevrilecek metin:";
            // lblKarakter
            this.lblKarakter.Location = new System.Drawing.Point(478, 86);
            this.lblKarakter.Name = "lblKarakter";
            this.lblKarakter.Size = new System.Drawing.Size(200, 18);
            this.lblKarakter.Text = "0 / 500 bayt";
            this.lblKarakter.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // txtKaynak
            this.txtKaynak.Location = new System.Drawing.Point(14, 106);
            this.txtKaynak.Name = "txtKaynak";
            this.txtKaynak.Size = new System.Drawing.Size(664, 150);
            this.txtKaynak.TabIndex = 4;
            this.txtKaynak.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKaynak.Multiline = true;
            this.txtKaynak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKaynak.TextChanged += new System.EventHandler(this.txtKaynak_TextChanged);
            // btnCevir
            this.btnCevir.Location = new System.Drawing.Point(14, 266);
            this.btnCevir.Name = "btnCevir";
            this.btnCevir.Size = new System.Drawing.Size(180, 36);
            this.btnCevir.TabIndex = 5;
            this.btnCevir.Text = "Çevir  (Ctrl+Enter)";
            this.btnCevir.UseVisualStyleBackColor = true;
            this.btnCevir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCevir.Click += new System.EventHandler(this.btnCevir_Click);
            // btnIptal
            this.btnIptal.Location = new System.Drawing.Point(202, 266);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 36);
            this.btnIptal.TabIndex = 6;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Enabled = false;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(300, 266);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(90, 36);
            this.btnTemizle.TabIndex = 7;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // pbIstek
            this.pbIstek.Location = new System.Drawing.Point(400, 274);
            this.pbIstek.Name = "pbIstek";
            this.pbIstek.Size = new System.Drawing.Size(278, 20);
            this.pbIstek.MarqueeAnimationSpeed = 30;
            this.pbIstek.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pbIstek.Visible = false;
            // lblCeviri
            this.lblCeviri.Location = new System.Drawing.Point(14, 314);
            this.lblCeviri.Name = "lblCeviri";
            this.lblCeviri.Size = new System.Drawing.Size(300, 18);
            this.lblCeviri.Text = "Çeviri:";
            // lblEslesme
            this.lblEslesme.Location = new System.Drawing.Point(378, 314);
            this.lblEslesme.Name = "lblEslesme";
            this.lblEslesme.Size = new System.Drawing.Size(300, 18);
            this.lblEslesme.Text = "";
            this.lblEslesme.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblEslesme.ForeColor = System.Drawing.Color.DimGray;
            // txtSonuc
            this.txtSonuc.Location = new System.Drawing.Point(14, 334);
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.Size = new System.Drawing.Size(664, 170);
            this.txtSonuc.TabIndex = 8;
            this.txtSonuc.BackColor = System.Drawing.Color.White;
            this.txtSonuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.ReadOnly = true;
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // btnKopyala
            this.btnKopyala.Location = new System.Drawing.Point(14, 514);
            this.btnKopyala.Name = "btnKopyala";
            this.btnKopyala.Size = new System.Drawing.Size(110, 34);
            this.btnKopyala.TabIndex = 9;
            this.btnKopyala.Text = "Kopyala";
            this.btnKopyala.UseVisualStyleBackColor = true;
            this.btnKopyala.Click += new System.EventHandler(this.btnKopyala_Click);
            // btnSesliOku
            this.btnSesliOku.Location = new System.Drawing.Point(132, 514);
            this.btnSesliOku.Name = "btnSesliOku";
            this.btnSesliOku.Size = new System.Drawing.Size(130, 34);
            this.btnSesliOku.TabIndex = 10;
            this.btnSesliOku.Text = "Sesli Oku";
            this.btnSesliOku.UseVisualStyleBackColor = true;
            this.btnSesliOku.Click += new System.EventHandler(this.btnSesliOku_Click);
            // lblSure
            this.lblSure.Location = new System.Drawing.Point(272, 522);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(406, 18);
            this.lblSure.Text = "";
            this.lblSure.ForeColor = System.Drawing.Color.DimGray;
            // grpGecmis
            this.grpGecmis.Controls.Add(this.lstGecmis);
            this.grpGecmis.Controls.Add(this.lblGecmisSayi);
            this.grpGecmis.Controls.Add(this.lblGecmisIpucu);
            this.grpGecmis.Controls.Add(this.btnGecmisKaydet);
            this.grpGecmis.Controls.Add(this.btnGecmisTemizle);
            // grpGecmis
            this.grpGecmis.Location = new System.Drawing.Point(726, 48);
            this.grpGecmis.Name = "grpGecmis";
            this.grpGecmis.Size = new System.Drawing.Size(362, 572);
            this.grpGecmis.TabIndex = 11;
            this.grpGecmis.Text = "Çeviri Geçmişi";
            // lstGecmis
            this.lstGecmis.Location = new System.Drawing.Point(12, 24);
            this.lstGecmis.Name = "lstGecmis";
            this.lstGecmis.Size = new System.Drawing.Size(338, 440);
            this.lstGecmis.TabIndex = 12;
            this.lstGecmis.HorizontalScrollbar = true;
            this.lstGecmis.IntegralHeight = false;
            this.lstGecmis.SelectedIndexChanged += new System.EventHandler(this.lstGecmis_SelectedIndexChanged);
            // lblGecmisSayi
            this.lblGecmisSayi.Location = new System.Drawing.Point(12, 470);
            this.lblGecmisSayi.Name = "lblGecmisSayi";
            this.lblGecmisSayi.Size = new System.Drawing.Size(338, 18);
            this.lblGecmisSayi.Text = "0 kayıt";
            // lblGecmisIpucu
            this.lblGecmisIpucu.Location = new System.Drawing.Point(12, 490);
            this.lblGecmisIpucu.Name = "lblGecmisIpucu";
            this.lblGecmisIpucu.Size = new System.Drawing.Size(338, 32);
            this.lblGecmisIpucu.Text = "Bir kayda tıklayınca metin, diller ve çeviri geri yüklenir.";
            this.lblGecmisIpucu.ForeColor = System.Drawing.Color.DimGray;
            // btnGecmisKaydet
            this.btnGecmisKaydet.Location = new System.Drawing.Point(12, 524);
            this.btnGecmisKaydet.Name = "btnGecmisKaydet";
            this.btnGecmisKaydet.Size = new System.Drawing.Size(200, 34);
            this.btnGecmisKaydet.TabIndex = 13;
            this.btnGecmisKaydet.Text = "Geçmişi Dosyaya Kaydet (.txt)";
            this.btnGecmisKaydet.UseVisualStyleBackColor = true;
            this.btnGecmisKaydet.Click += new System.EventHandler(this.btnGecmisKaydet_Click);
            // btnGecmisTemizle
            this.btnGecmisTemizle.Location = new System.Drawing.Point(220, 524);
            this.btnGecmisTemizle.Name = "btnGecmisTemizle";
            this.btnGecmisTemizle.Size = new System.Drawing.Size(130, 34);
            this.btnGecmisTemizle.TabIndex = 14;
            this.btnGecmisTemizle.Text = "Geçmişi Temizle";
            this.btnGecmisTemizle.UseVisualStyleBackColor = true;
            this.btnGecmisTemizle.Click += new System.EventHandler(this.btnGecmisTemizle_Click);
            // lblBilgi
            this.lblBilgi.Location = new System.Drawing.Point(12, 628);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(1076, 18);
            this.lblBilgi.Text = "Servis: MyMemory (api.mymemory.translated.net, anahtarsız)  ·  Tek seferde en fazla 500 bayt  ·  Ctrl+Enter: çevir  ·  F12: ekran görüntüsü";
            this.lblBilgi.ForeColor = System.Drawing.Color.DimGray;
            // toolTip
            this.toolTip.SetToolTip(this.btnDilDegistir, "Kaynak ve hedef dili yer değiştir");
            this.toolTip.SetToolTip(this.btnSesliOku, "Çeviriyi hedef dilin sesiyle okut");
            this.toolTip.SetToolTip(this.lblKarakter, "MyMemory tek istekte en fazla 500 bayt kabul eder (Türkçe harfler 2 bayt)");
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 656);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.grpGecmis);
            this.Controls.Add(this.grpCeviri);
            this.Controls.Add(this.pnlDurum);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Çok Dilli Sözlük ve Çeviri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.pnlDurum.ResumeLayout(false);
            this.grpCeviri.ResumeLayout(false);
            this.grpCeviri.PerformLayout();
            this.grpGecmis.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.GroupBox grpCeviri;
        private System.Windows.Forms.Label lblKaynakDil;
        private System.Windows.Forms.ComboBox cmbKaynakDil;
        private System.Windows.Forms.Button btnDilDegistir;
        private System.Windows.Forms.Label lblHedefDil;
        private System.Windows.Forms.ComboBox cmbHedefDil;
        private System.Windows.Forms.Label lblKaynakMetin;
        private System.Windows.Forms.Label lblKarakter;
        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.ProgressBar pbIstek;
        private System.Windows.Forms.Label lblCeviri;
        private System.Windows.Forms.Label lblEslesme;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.Button btnSesliOku;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.GroupBox grpGecmis;
        private System.Windows.Forms.ListBox lstGecmis;
        private System.Windows.Forms.Label lblGecmisSayi;
        private System.Windows.Forms.Label lblGecmisIpucu;
        private System.Windows.Forms.Button btnGecmisKaydet;
        private System.Windows.Forms.Button btnGecmisTemizle;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
