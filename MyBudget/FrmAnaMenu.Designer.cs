namespace MyBudget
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
            this.btnHarcama = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.btnKisiKart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnHarcama
            // 
            this.btnHarcama.Location = new System.Drawing.Point(141, 44);
            this.btnHarcama.Name = "btnHarcama";
            this.btnHarcama.Size = new System.Drawing.Size(200, 50);
            this.btnHarcama.TabIndex = 0;
            this.btnHarcama.Text = "Harcama Girisi";
            this.btnHarcama.UseVisualStyleBackColor = true;
            this.btnHarcama.Click += new System.EventHandler(this.btnHarcama_Click);
            // 
            // btnRapor
            // 
            this.btnRapor.Location = new System.Drawing.Point(141, 122);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(200, 50);
            this.btnRapor.TabIndex = 1;
            this.btnRapor.Text = "Aylık Rapor";
            this.btnRapor.UseVisualStyleBackColor = true;
            // 
            // btnKisiKart
            // 
            this.btnKisiKart.Location = new System.Drawing.Point(141, 195);
            this.btnKisiKart.Name = "btnKisiKart";
            this.btnKisiKart.Size = new System.Drawing.Size(200, 50);
            this.btnKisiKart.TabIndex = 2;
            this.btnKisiKart.Text = "Kisi Kart Giris";
            this.btnKisiKart.UseVisualStyleBackColor = true;
            // 
            // FrmAnaMenu
            // 
            this.ClientSize = new System.Drawing.Size(929, 443);
            this.Controls.Add(this.btnKisiKart);
            this.Controls.Add(this.btnRapor);
            this.Controls.Add(this.btnHarcama);
            this.Name = "FrmAnaMenu";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.ResumeLayout(false);

        }



        #endregion

        private System.Windows.Forms.Button btnHarcama;
        private System.Windows.Forms.Button btnRapor;
        private System.Windows.Forms.Button btnKisiKart;
    }
}

