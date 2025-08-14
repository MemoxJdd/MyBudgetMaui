namespace MyBudgetUI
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
            cmbKisi = new ComboBox();
            cmbKart = new ComboBox();
            dtpTarih = new DateTimePicker();
            txtTutar = new TextBox();
            txtAciklama = new TextBox();
            nudTaksitSayisi = new NumericUpDown();
            chkOrtakMi = new CheckBox();
            btnKaydet = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            ((System.ComponentModel.ISupportInitialize)nudTaksitSayisi).BeginInit();
            SuspendLayout();
            // 
            // cmbKisi
            // 
            cmbKisi.FormattingEnabled = true;
            cmbKisi.Location = new Point(126, 82);
            cmbKisi.Margin = new Padding(3, 4, 3, 4);
            cmbKisi.Name = "cmbKisi";
            cmbKisi.Size = new Size(161, 28);
            cmbKisi.TabIndex = 0;
            // 
            // cmbKart
            // 
            cmbKart.FormattingEnabled = true;
            cmbKart.Location = new Point(126, 140);
            cmbKart.Margin = new Padding(3, 4, 3, 4);
            cmbKart.Name = "cmbKart";
            cmbKart.Size = new Size(221, 28);
            cmbKart.TabIndex = 1;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(126, 195);
            dtpTarih.Margin = new Padding(3, 4, 3, 4);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(231, 27);
            dtpTarih.TabIndex = 2;
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(126, 251);
            txtTutar.Margin = new Padding(3, 4, 3, 4);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(200, 27);
            txtTutar.TabIndex = 3;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(126, 310);
            txtAciklama.Margin = new Padding(3, 4, 3, 4);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(254, 27);
            txtAciklama.TabIndex = 4;
            // 
            // nudTaksitSayisi
            // 
            nudTaksitSayisi.Location = new Point(126, 392);
            nudTaksitSayisi.Margin = new Padding(3, 4, 3, 4);
            nudTaksitSayisi.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nudTaksitSayisi.Name = "nudTaksitSayisi";
            nudTaksitSayisi.Size = new Size(254, 27);
            nudTaksitSayisi.TabIndex = 5;
            // 
            // chkOrtakMi
            // 
            chkOrtakMi.AutoSize = true;
            chkOrtakMi.Location = new Point(126, 436);
            chkOrtakMi.Margin = new Padding(3, 4, 3, 4);
            chkOrtakMi.Name = "chkOrtakMi";
            chkOrtakMi.Size = new Size(88, 24);
            chkOrtakMi.TabIndex = 6;
            chkOrtakMi.Text = "Ortak mi";
            chkOrtakMi.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(126, 506);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(95, 29);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 90);
            label1.Name = "label1";
            label1.Size = new Size(32, 20);
            label1.TabIndex = 8;
            label1.Text = "Kişi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 148);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 9;
            label2.Text = "Kredi Kart";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 202);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 10;
            label3.Text = "Tarih";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 258);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 11;
            label4.Text = "Tutar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 317);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 12;
            label5.Text = "Açiklama";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(27, 394);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 13;
            label6.Text = "Taksit Sayısı";
            // 
            // button1
            // 
            button1.Location = new Point(482, 79);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 14;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(126, 357);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(256, 28);
            cmbKategori.TabIndex = 15;
            cmbKategori.MouseDoubleClick += cmbKategori_MouseDoubleClick;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(27, 357);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(66, 20);
            lblKategori.TabIndex = 16;
            lblKategori.Text = "Kategori";
            // 
            // FrmHarcamaGiris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1093, 726);
            Controls.Add(lblKategori);
            Controls.Add(cmbKategori);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKaydet);
            Controls.Add(chkOrtakMi);
            Controls.Add(nudTaksitSayisi);
            Controls.Add(txtAciklama);
            Controls.Add(txtTutar);
            Controls.Add(dtpTarih);
            Controls.Add(cmbKart);
            Controls.Add(cmbKisi);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmHarcamaGiris";
            Text = "Harcama";
            Load += FrmHarcamaGiris_Load;
            ((System.ComponentModel.ISupportInitialize)nudTaksitSayisi).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ComboBox cmbKisi;
        public System.Windows.Forms.ComboBox cmbKart;
        public System.Windows.Forms.DateTimePicker dtpTarih;
        public System.Windows.Forms.TextBox txtTutar;
        public System.Windows.Forms.TextBox txtAciklama;
        public System.Windows.Forms.NumericUpDown nudTaksitSayisi;
        public System.Windows.Forms.CheckBox chkOrtakMi;
        public System.Windows.Forms.Button btnKaydet;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
        private ComboBox cmbKategori;
        private Label lblKategori;
    }
}