namespace MyBudgetUI
{
    partial class FrmAnaMenu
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
            label4 = new Label();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            label4.Location = new Point(148, 9);
            label4.Name = "label4";
            label4.Size = new Size(489, 62);
            label4.TabIndex = 14;
            label4.Text = "Aile Bütçesi Yönetimi";
            // 
            // FrmAnaMenu
            // 
            ClientSize = new Size(988, 753);
            Controls.Add(label4);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            MaximizeBox = false;
            Name = "FrmAnaMenu";
            Load += FrmAnaMenu_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Label label4;
        private Button btnKategoriEkle;
        private Button btnKisiEkle;
        private Button btnBankaEkle;
        private Button btnHarcamaEkle;
        private Button btnKrediKartEkle;
        private Button btnHarcamaListesi;
        private Button btnKartEkstre;        
        private Button btnAylikRapor;
        private Button btnKisiselRapor;
        private Button btnVeriTemizle;
        private Button btnKategoriRapor;
    }
}

