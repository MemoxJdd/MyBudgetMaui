namespace MyBudget
{
    partial class FrmHarcamaGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbKisi = new System.Windows.Forms.ComboBox();
            this.cmbKart = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.nudTaksitSayisi = new System.Windows.Forms.NumericUpDown();
            this.chkOrtakMi = new System.Windows.Forms.CheckBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudTaksitSayisi)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbKisi
            // 
            this.cmbKisi.FormattingEnabled = true;
            this.cmbKisi.Location = new System.Drawing.Point(126, 66);
            this.cmbKisi.Name = "cmbKisi";
            this.cmbKisi.Size = new System.Drawing.Size(161, 24);
            this.cmbKisi.TabIndex = 0;
            // 
            // cmbKart
            // 
            this.cmbKart.FormattingEnabled = true;
            this.cmbKart.Location = new System.Drawing.Point(126, 112);
            this.cmbKart.Name = "cmbKart";
            this.cmbKart.Size = new System.Drawing.Size(161, 24);
            this.cmbKart.TabIndex = 1;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Location = new System.Drawing.Point(126, 156);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(200, 22);
            this.dtpTarih.TabIndex = 2;
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(126, 201);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(200, 22);
            this.txtTutar.TabIndex = 3;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(126, 248);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(254, 22);
            this.txtAciklama.TabIndex = 4;
            // 
            // nudTaksitSayisi
            // 
            this.nudTaksitSayisi.Location = new System.Drawing.Point(126, 301);
            this.nudTaksitSayisi.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudTaksitSayisi.Name = "nudTaksitSayisi";
            this.nudTaksitSayisi.Size = new System.Drawing.Size(254, 22);
            this.nudTaksitSayisi.TabIndex = 5;
            // 
            // chkOrtakMi
            // 
            this.chkOrtakMi.AutoSize = true;
            this.chkOrtakMi.Location = new System.Drawing.Point(126, 349);
            this.chkOrtakMi.Name = "chkOrtakMi";
            this.chkOrtakMi.Size = new System.Drawing.Size(78, 20);
            this.chkOrtakMi.TabIndex = 6;
            this.chkOrtakMi.Text = "Ortak mi";
            this.chkOrtakMi.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(126, 405);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(95, 23);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // FrmHarcamaGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1093, 581);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.chkOrtakMi);
            this.Controls.Add(this.nudTaksitSayisi);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtTutar);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.cmbKart);
            this.Controls.Add(this.cmbKisi);
            this.Name = "FrmHarcamaGiris";
            this.Text = "Harcama";
            this.Load += new System.EventHandler(this.FrmHarcamaGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTaksitSayisi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbKisi;
        private System.Windows.Forms.ComboBox cmbKart;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.NumericUpDown nudTaksitSayisi;
        private System.Windows.Forms.CheckBox chkOrtakMi;
        private System.Windows.Forms.Button btnKaydet;
    }
}