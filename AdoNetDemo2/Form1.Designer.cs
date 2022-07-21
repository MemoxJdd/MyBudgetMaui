namespace AdoNetDemo2
{
    partial class Form1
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
            this.btnEkle = new System.Windows.Forms.Button();
            this.gbxKategori = new System.Windows.Forms.GroupBox();
            this.rdbKiraci = new System.Windows.Forms.RadioButton();
            this.rdbMulkSahibi = new System.Windows.Forms.RadioButton();
            this.tbxSonTarih = new System.Windows.Forms.TextBox();
            this.lbllastDate = new System.Windows.Forms.Label();
            this.tbxIlkTarih = new System.Windows.Forms.TextBox();
            this.lblFirstDate = new System.Windows.Forms.Label();
            this.tbxDaireId = new System.Windows.Forms.TextBox();
            this.lblFlatId = new System.Windows.Forms.Label();
            this.tbxTelefon = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.dgwUyeler = new System.Windows.Forms.DataGridView();
            this.gbxKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUyeler)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(333, 514);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(139, 40);
            this.btnEkle.TabIndex = 17;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            // 
            // gbxKategori
            // 
            this.gbxKategori.Controls.Add(this.rdbKiraci);
            this.gbxKategori.Controls.Add(this.rdbMulkSahibi);
            this.gbxKategori.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbxKategori.Location = new System.Drawing.Point(576, 283);
            this.gbxKategori.Name = "gbxKategori";
            this.gbxKategori.Size = new System.Drawing.Size(170, 134);
            this.gbxKategori.TabIndex = 16;
            this.gbxKategori.TabStop = false;
            this.gbxKategori.Text = "Kategori";
            // 
            // rdbKiraci
            // 
            this.rdbKiraci.AutoSize = true;
            this.rdbKiraci.Location = new System.Drawing.Point(18, 59);
            this.rdbKiraci.Name = "rdbKiraci";
            this.rdbKiraci.Size = new System.Drawing.Size(73, 24);
            this.rdbKiraci.TabIndex = 1;
            this.rdbKiraci.Text = "Kiracı";
            this.rdbKiraci.UseVisualStyleBackColor = true;
            // 
            // rdbMulkSahibi
            // 
            this.rdbMulkSahibi.AutoSize = true;
            this.rdbMulkSahibi.Checked = true;
            this.rdbMulkSahibi.Location = new System.Drawing.Point(18, 21);
            this.rdbMulkSahibi.Name = "rdbMulkSahibi";
            this.rdbMulkSahibi.Size = new System.Drawing.Size(111, 24);
            this.rdbMulkSahibi.TabIndex = 0;
            this.rdbMulkSahibi.TabStop = true;
            this.rdbMulkSahibi.Text = "MulkSahibi";
            this.rdbMulkSahibi.UseVisualStyleBackColor = true;
            // 
            // tbxSonTarih
            // 
            this.tbxSonTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tbxSonTarih.Location = new System.Drawing.Point(333, 478);
            this.tbxSonTarih.Name = "tbxSonTarih";
            this.tbxSonTarih.Size = new System.Drawing.Size(139, 30);
            this.tbxSonTarih.TabIndex = 11;
            // 
            // lbllastDate
            // 
            this.lbllastDate.AutoSize = true;
            this.lbllastDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbllastDate.Location = new System.Drawing.Point(209, 478);
            this.lbllastDate.Name = "lbllastDate";
            this.lbllastDate.Size = new System.Drawing.Size(98, 25);
            this.lbllastDate.TabIndex = 6;
            this.lbllastDate.Text = "Son Tarih";
            // 
            // tbxIlkTarih
            // 
            this.tbxIlkTarih.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tbxIlkTarih.Location = new System.Drawing.Point(333, 430);
            this.tbxIlkTarih.Name = "tbxIlkTarih";
            this.tbxIlkTarih.Size = new System.Drawing.Size(139, 30);
            this.tbxIlkTarih.TabIndex = 12;
            // 
            // lblFirstDate
            // 
            this.lblFirstDate.AutoSize = true;
            this.lblFirstDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFirstDate.Location = new System.Drawing.Point(209, 430);
            this.lblFirstDate.Name = "lblFirstDate";
            this.lblFirstDate.Size = new System.Drawing.Size(80, 25);
            this.lblFirstDate.TabIndex = 7;
            this.lblFirstDate.Text = "ilk Tarih";
            // 
            // tbxDaireId
            // 
            this.tbxDaireId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tbxDaireId.Location = new System.Drawing.Point(333, 387);
            this.tbxDaireId.Name = "tbxDaireId";
            this.tbxDaireId.Size = new System.Drawing.Size(139, 30);
            this.tbxDaireId.TabIndex = 13;
            // 
            // lblFlatId
            // 
            this.lblFlatId.AutoSize = true;
            this.lblFlatId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFlatId.Location = new System.Drawing.Point(209, 387);
            this.lblFlatId.Name = "lblFlatId";
            this.lblFlatId.Size = new System.Drawing.Size(79, 25);
            this.lblFlatId.TabIndex = 8;
            this.lblFlatId.Text = "Daire Id";
            // 
            // tbxTelefon
            // 
            this.tbxTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tbxTelefon.Location = new System.Drawing.Point(333, 337);
            this.tbxTelefon.Name = "tbxTelefon";
            this.tbxTelefon.Size = new System.Drawing.Size(139, 30);
            this.tbxTelefon.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(209, 337);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "Telefon";
            // 
            // tbxName
            // 
            this.tbxName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tbxName.Location = new System.Drawing.Point(333, 292);
            this.tbxName.Name = "tbxName";
            this.tbxName.Size = new System.Drawing.Size(139, 30);
            this.tbxName.TabIndex = 15;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblName.Location = new System.Drawing.Point(209, 292);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(99, 25);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "Ad Soyad";
            // 
            // dgwUyeler
            // 
            this.dgwUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwUyeler.Location = new System.Drawing.Point(197, 111);
            this.dgwUyeler.Name = "dgwUyeler";
            this.dgwUyeler.RowHeadersWidth = 51;
            this.dgwUyeler.RowTemplate.Height = 24;
            this.dgwUyeler.Size = new System.Drawing.Size(788, 158);
            this.dgwUyeler.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 665);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.gbxKategori);
            this.Controls.Add(this.tbxSonTarih);
            this.Controls.Add(this.lbllastDate);
            this.Controls.Add(this.tbxIlkTarih);
            this.Controls.Add(this.lblFirstDate);
            this.Controls.Add(this.tbxDaireId);
            this.Controls.Add(this.lblFlatId);
            this.Controls.Add(this.tbxTelefon);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.dgwUyeler);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbxKategori.ResumeLayout(false);
            this.gbxKategori.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUyeler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.GroupBox gbxKategori;
        private System.Windows.Forms.RadioButton rdbKiraci;
        private System.Windows.Forms.RadioButton rdbMulkSahibi;
        private System.Windows.Forms.TextBox tbxSonTarih;
        private System.Windows.Forms.Label lbllastDate;
        private System.Windows.Forms.TextBox tbxIlkTarih;
        private System.Windows.Forms.Label lblFirstDate;
        private System.Windows.Forms.TextBox tbxDaireId;
        private System.Windows.Forms.Label lblFlatId;
        private System.Windows.Forms.TextBox tbxTelefon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.DataGridView dgwUyeler;
    }
}

