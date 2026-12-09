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
            this.lblKaynakDil = new System.Windows.Forms.Label();
            this.cmbKaynakDil = new System.Windows.Forms.ComboBox();
            this.lblHedefDil = new System.Windows.Forms.Label();
            this.cmbHedefDil = new System.Windows.Forms.ComboBox();
            this.txtKaynak = new System.Windows.Forms.TextBox();
            this.btnCevir = new System.Windows.Forms.Button();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // lblKaynakDil
            this.lblKaynakDil.Location = new System.Drawing.Point(12, 12);
            this.lblKaynakDil.Name = "lblKaynakDil";
            this.lblKaynakDil.Size = new System.Drawing.Size(200, 18);
            this.lblKaynakDil.Text = "Kaynak dil:";
            // cmbKaynakDil
            this.cmbKaynakDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.Location = new System.Drawing.Point(12, 32);
            this.cmbKaynakDil.Name = "cmbKaynakDil";
            this.cmbKaynakDil.Size = new System.Drawing.Size(270, 25);
            this.cmbKaynakDil.TabIndex = 0;
            // lblHedefDil
            this.lblHedefDil.Location = new System.Drawing.Point(298, 12);
            this.lblHedefDil.Name = "lblHedefDil";
            this.lblHedefDil.Size = new System.Drawing.Size(200, 18);
            this.lblHedefDil.Text = "Hedef dil:";
            // cmbHedefDil
            this.cmbHedefDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHedefDil.Location = new System.Drawing.Point(298, 32);
            this.cmbHedefDil.Name = "cmbHedefDil";
            this.cmbHedefDil.Size = new System.Drawing.Size(270, 25);
            this.cmbHedefDil.TabIndex = 1;
            // txtKaynak
            this.txtKaynak.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKaynak.Location = new System.Drawing.Point(12, 70);
            this.txtKaynak.Multiline = true;
            this.txtKaynak.Name = "txtKaynak";
            this.txtKaynak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKaynak.Size = new System.Drawing.Size(556, 120);
            this.txtKaynak.TabIndex = 2;
            // btnCevir
            this.btnCevir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCevir.Location = new System.Drawing.Point(12, 200);
            this.btnCevir.Name = "btnCevir";
            this.btnCevir.Size = new System.Drawing.Size(140, 34);
            this.btnCevir.TabIndex = 3;
            this.btnCevir.Text = "Çevir";
            this.btnCevir.UseVisualStyleBackColor = true;
            this.btnCevir.Click += new System.EventHandler(this.btnCevir_Click);
            // txtSonuc
            this.txtSonuc.BackColor = System.Drawing.Color.White;
            this.txtSonuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSonuc.Location = new System.Drawing.Point(12, 244);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.ReadOnly = true;
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSonuc.Size = new System.Drawing.Size(556, 120);
            this.txtSonuc.TabIndex = 4;
            // lblDurum
            this.lblDurum.Location = new System.Drawing.Point(12, 374);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(556, 18);
            this.lblDurum.Text = "Hazır";
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 404);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtSonuc);
            this.Controls.Add(this.btnCevir);
            this.Controls.Add(this.txtKaynak);
            this.Controls.Add(this.cmbHedefDil);
            this.Controls.Add(this.lblHedefDil);
            this.Controls.Add(this.cmbKaynakDil);
            this.Controls.Add(this.lblKaynakDil);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Çeviri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKaynakDil;
        private System.Windows.Forms.ComboBox cmbKaynakDil;
        private System.Windows.Forms.Label lblHedefDil;
        private System.Windows.Forms.ComboBox cmbHedefDil;
        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.Label lblDurum;
    }
}
