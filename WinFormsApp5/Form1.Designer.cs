namespace WinFormsApp5
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblLeftRaket = new System.Windows.Forms.Label();
            this.lblright = new System.Windows.Forms.Label();
            this.lblTop = new System.Windows.Forms.Label();
            this.lbbot = new System.Windows.Forms.Label();
            this.lblrigtraket = new System.Windows.Forms.Label();
            this.lblLeft = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.timer4 = new System.Windows.Forms.Timer(this.components);
            this.timer5 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLeftRaket
            // 
            this.lblLeftRaket.BackColor = System.Drawing.Color.White;
            this.lblLeftRaket.Location = new System.Drawing.Point(66, 241);
            this.lblLeftRaket.Name = "lblLeftRaket";
            this.lblLeftRaket.Size = new System.Drawing.Size(21, 279);
            this.lblLeftRaket.TabIndex = 0;
            // 
            // lblright
            // 
            this.lblright.BackColor = System.Drawing.Color.Red;
            this.lblright.Location = new System.Drawing.Point(1443, -1);
            this.lblright.Name = "lblright";
            this.lblright.Size = new System.Drawing.Size(20, 810);
            this.lblright.TabIndex = 0;
            // 
            // lblTop
            // 
            this.lblTop.BackColor = System.Drawing.Color.Red;
            this.lblTop.ForeColor = System.Drawing.Color.Red;
            this.lblTop.Location = new System.Drawing.Point(12, -1);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(1430, 10);
            this.lblTop.TabIndex = 0;
            // 
            // lbbot
            // 
            this.lbbot.BackColor = System.Drawing.Color.Red;
            this.lbbot.ForeColor = System.Drawing.Color.Red;
            this.lbbot.Location = new System.Drawing.Point(12, 799);
            this.lbbot.Name = "lbbot";
            this.lbbot.Size = new System.Drawing.Size(1425, 10);
            this.lbbot.TabIndex = 0;
            // 
            // lblrigtraket
            // 
            this.lblrigtraket.BackColor = System.Drawing.Color.White;
            this.lblrigtraket.Location = new System.Drawing.Point(1348, 241);
            this.lblrigtraket.Name = "lblrigtraket";
            this.lblrigtraket.Size = new System.Drawing.Size(21, 279);
            this.lblrigtraket.TabIndex = 0;
            // 
            // lblLeft
            // 
            this.lblLeft.BackColor = System.Drawing.Color.Red;
            this.lblLeft.Location = new System.Drawing.Point(-8, -1);
            this.lblLeft.Name = "lblLeft";
            this.lblLeft.Size = new System.Drawing.Size(20, 810);
            this.lblLeft.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(107, 360);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(47, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.Timer2_Tick);
            // 
            // timer3
            // 
            this.timer3.Tick += new System.EventHandler(this.Timer3_Tick);
            // 
            // timer4
            // 
            this.timer4.Tick += new System.EventHandler(this.Timer4_Tick);
            // 
            // timer5
            // 
            this.timer5.Tick += new System.EventHandler(this.Timer5_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1451, 803);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblLeft);
            this.Controls.Add(this.lblright);
            this.Controls.Add(this.lbbot);
            this.Controls.Add(this.lblTop);
            this.Controls.Add(this.lblrigtraket);
            this.Controls.Add(this.lblLeftRaket);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Label lblLeftRaket;
        private Label lblright;
        private Label lblTop;
        private Label lbbot;
        private Label lblrigtraket;
        private Label lblLeft;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
    }
}