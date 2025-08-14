namespace MyBudgetUI
{
    partial class FrmKisiselHarcamaEkstre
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
            lblKisi = new Label();
            cmbKart = new ComboBox();
            cmbKisi = new ComboBox();
            lblKart = new Label();
            lblDonem = new Label();
            cmbDonem = new ComboBox();
            btnListele = new Button();
            dgvHarcamaEkstre = new DataGridView();
            lblToplam = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHarcamaEkstre).BeginInit();
            SuspendLayout();
            // 
            // lblKisi
            // 
            lblKisi.AutoSize = true;
            lblKisi.Location = new Point(25, 20);
            lblKisi.Name = "lblKisi";
            lblKisi.Size = new Size(32, 20);
            lblKisi.TabIndex = 0;
            lblKisi.Text = "Kişi";
            // 
            // cmbKart
            // 
            cmbKart.FormattingEnabled = true;
            cmbKart.Location = new Point(333, 12);
            cmbKart.Name = "cmbKart";
            cmbKart.Size = new Size(281, 28);
            cmbKart.TabIndex = 1;
            // 
            // cmbKisi
            // 
            cmbKisi.FormattingEnabled = true;
            cmbKisi.Location = new Point(71, 13);
            cmbKisi.Name = "cmbKisi";
            cmbKisi.Size = new Size(163, 28);
            cmbKisi.TabIndex = 2;
            // 
            // lblKart
            // 
            lblKart.AutoSize = true;
            lblKart.Location = new Point(252, 16);
            lblKart.Name = "lblKart";
            lblKart.Size = new Size(36, 20);
            lblKart.TabIndex = 3;
            lblKart.Text = "Kart";
            // 
            // lblDonem
            // 
            lblDonem.AutoSize = true;
            lblDonem.Location = new Point(620, 20);
            lblDonem.Name = "lblDonem";
            lblDonem.Size = new Size(58, 20);
            lblDonem.TabIndex = 4;
            lblDonem.Text = "Dönem";
            // 
            // cmbDonem
            // 
            cmbDonem.FormattingEnabled = true;
            cmbDonem.Location = new Point(697, 13);
            cmbDonem.Name = "cmbDonem";
            cmbDonem.Size = new Size(154, 28);
            cmbDonem.TabIndex = 5;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(71, 56);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(124, 30);
            btnListele.TabIndex = 6;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            // 
            // dgvHarcamaEkstre
            // 
            dgvHarcamaEkstre.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHarcamaEkstre.Location = new Point(31, 101);
            dgvHarcamaEkstre.Name = "dgvHarcamaEkstre";
            dgvHarcamaEkstre.RowHeadersWidth = 51;
            dgvHarcamaEkstre.Size = new Size(931, 651);
            dgvHarcamaEkstre.TabIndex = 7;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(782, 66);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(59, 20);
            lblToplam.TabIndex = 8;
            lblToplam.Text = "Toplam";
            // 
            // FrmKisiselHarcamaEkstre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(988, 783);
            Controls.Add(lblToplam);
            Controls.Add(dgvHarcamaEkstre);
            Controls.Add(btnListele);
            Controls.Add(cmbDonem);
            Controls.Add(lblDonem);
            Controls.Add(lblKart);
            Controls.Add(cmbKisi);
            Controls.Add(cmbKart);
            Controls.Add(lblKisi);
            Name = "FrmKisiselHarcamaEkstre";
            Text = "FrmKisiselHarcamaEkstre";
            ((System.ComponentModel.ISupportInitialize)dgvHarcamaEkstre).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKisi;
        private ComboBox cmbKart;
        private ComboBox cmbKisi;
        private Label lblKart;
        private Label lblDonem;
        private ComboBox cmbDonem;
        private Button btnListele;
        private DataGridView dgvHarcamaEkstre;
        private Label lblToplam;
    }
}