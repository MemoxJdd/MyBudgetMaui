namespace MenuStripKullanımı
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.aksiyonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.romantikToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.maceraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.korkuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.esaretinBedeliToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gladyatorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yuzuklerinEfendisiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.theNotebookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ameliaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.theNotebookToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aksiyonToolStripMenuItem,
            this.romantikToolStripMenuItem,
            this.maceraToolStripMenuItem,
            this.korkuToolStripMenuItem,
            this.toolStripComboBox1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(772, 39);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // aksiyonToolStripMenuItem
            // 
            this.aksiyonToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.esaretinBedeliToolStripMenuItem});
            this.aksiyonToolStripMenuItem.Name = "aksiyonToolStripMenuItem";
            this.aksiyonToolStripMenuItem.Size = new System.Drawing.Size(89, 33);
            this.aksiyonToolStripMenuItem.Text = "Aksiyon";
            // 
            // romantikToolStripMenuItem
            // 
            this.romantikToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ameliaToolStripMenuItem,
            this.theNotebookToolStripMenuItem1});
            this.romantikToolStripMenuItem.Name = "romantikToolStripMenuItem";
            this.romantikToolStripMenuItem.Size = new System.Drawing.Size(101, 29);
            this.romantikToolStripMenuItem.Text = "Romantik";
            // 
            // maceraToolStripMenuItem
            // 
            this.maceraToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gladyatorToolStripMenuItem,
            this.yuzuklerinEfendisiToolStripMenuItem});
            this.maceraToolStripMenuItem.Name = "maceraToolStripMenuItem";
            this.maceraToolStripMenuItem.Size = new System.Drawing.Size(83, 29);
            this.maceraToolStripMenuItem.Text = "Macera";
            // 
            // korkuToolStripMenuItem
            // 
            this.korkuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.theNotebookToolStripMenuItem});
            this.korkuToolStripMenuItem.Name = "korkuToolStripMenuItem";
            this.korkuToolStripMenuItem.Size = new System.Drawing.Size(87, 29);
            this.korkuToolStripMenuItem.Text = "Komedi";
            // 
            // esaretinBedeliToolStripMenuItem
            // 
            this.esaretinBedeliToolStripMenuItem.Name = "esaretinBedeliToolStripMenuItem";
            this.esaretinBedeliToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.esaretinBedeliToolStripMenuItem.Text = "Esaretin Bedeli";
            this.esaretinBedeliToolStripMenuItem.Click += new System.EventHandler(this.EsaretinBedeliToolStripMenuItem_Click);
            // 
            // gladyatorToolStripMenuItem
            // 
            this.gladyatorToolStripMenuItem.Name = "gladyatorToolStripMenuItem";
            this.gladyatorToolStripMenuItem.Size = new System.Drawing.Size(244, 30);
            this.gladyatorToolStripMenuItem.Text = "Gladyator";
            // 
            // yuzuklerinEfendisiToolStripMenuItem
            // 
            this.yuzuklerinEfendisiToolStripMenuItem.Name = "yuzuklerinEfendisiToolStripMenuItem";
            this.yuzuklerinEfendisiToolStripMenuItem.Size = new System.Drawing.Size(244, 30);
            this.yuzuklerinEfendisiToolStripMenuItem.Text = "Yuzuklerin Efendisi";
            // 
            // theNotebookToolStripMenuItem
            // 
            this.theNotebookToolStripMenuItem.Name = "theNotebookToolStripMenuItem";
            this.theNotebookToolStripMenuItem.Size = new System.Drawing.Size(237, 30);
            this.theNotebookToolStripMenuItem.Text = "Bing Bang Theory";
            // 
            // ameliaToolStripMenuItem
            // 
            this.ameliaToolStripMenuItem.Name = "ameliaToolStripMenuItem";
            this.ameliaToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.ameliaToolStripMenuItem.Text = "Amelia";
            // 
            // theNotebookToolStripMenuItem1
            // 
            this.theNotebookToolStripMenuItem1.Name = "theNotebookToolStripMenuItem1";
            this.theNotebookToolStripMenuItem1.Size = new System.Drawing.Size(224, 30);
            this.theNotebookToolStripMenuItem1.Text = "The Notebook";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.toolStripComboBox1.Items.AddRange(new object[] {
            "5",
            "4",
            "3",
            "2",
            "1"});
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 33);
            this.toolStripComboBox1.Text = "Puan Ver";
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.Color.White;
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.richTextBox1.Location = new System.Drawing.Point(34, 114);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(382, 494);
            this.richTextBox1.TabIndex = 2;
            this.richTextBox1.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(458, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Film Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(458, 179);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Puan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(559, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "-----";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(559, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 25);
            this.label4.TabIndex = 5;
            this.label4.Text = "----";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(772, 703);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aksiyonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem esaretinBedeliToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem romantikToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ameliaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem theNotebookToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem maceraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gladyatorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yuzuklerinEfendisiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem korkuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem theNotebookToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

