namespace WindowsFormsApp6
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.siteYonetimDataSet = new WindowsFormsApp6.SiteYonetimDataSet();
            this.uyelerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.uyelerTableAdapter = new WindowsFormsApp6.SiteYonetimDataSetTableAdapters.UyelerTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.ıdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kategoriIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.daireIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uyeAdSoyadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aidatTurIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telefonDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ılkTarihDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sonTarihDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.siteYonetimDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uyelerBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ıdDataGridViewTextBoxColumn,
            this.kategoriIdDataGridViewTextBoxColumn,
            this.daireIdDataGridViewTextBoxColumn,
            this.uyeAdSoyadDataGridViewTextBoxColumn,
            this.aidatTurIdDataGridViewTextBoxColumn,
            this.telefonDataGridViewTextBoxColumn,
            this.ılkTarihDataGridViewTextBoxColumn,
            this.sonTarihDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.uyelerBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(13, 294);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1526, 375);
            this.dataGridView1.TabIndex = 0;
            // 
            // siteYonetimDataSet
            // 
            this.siteYonetimDataSet.DataSetName = "SiteYonetimDataSet";
            this.siteYonetimDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // uyelerBindingSource
            // 
            this.uyelerBindingSource.DataMember = "Uyeler";
            this.uyelerBindingSource.DataSource = this.siteYonetimDataSet;
            // 
            // uyelerTableAdapter
            // 
            this.uyelerTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(279, 19);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(148, 30);
            this.textBox1.TabIndex = 2;
            // 
            // ıdDataGridViewTextBoxColumn
            // 
            this.ıdDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.ıdDataGridViewTextBoxColumn.FillWeight = 44.17906F;
            this.ıdDataGridViewTextBoxColumn.HeaderText = "Id";
            this.ıdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ıdDataGridViewTextBoxColumn.Name = "ıdDataGridViewTextBoxColumn";
            this.ıdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // kategoriIdDataGridViewTextBoxColumn
            // 
            this.kategoriIdDataGridViewTextBoxColumn.DataPropertyName = "KategoriId";
            this.kategoriIdDataGridViewTextBoxColumn.FillWeight = 85.5615F;
            this.kategoriIdDataGridViewTextBoxColumn.HeaderText = "KategoriId";
            this.kategoriIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.kategoriIdDataGridViewTextBoxColumn.Name = "kategoriIdDataGridViewTextBoxColumn";
            // 
            // daireIdDataGridViewTextBoxColumn
            // 
            this.daireIdDataGridViewTextBoxColumn.DataPropertyName = "DaireId";
            this.daireIdDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.daireIdDataGridViewTextBoxColumn.HeaderText = "DaireId";
            this.daireIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.daireIdDataGridViewTextBoxColumn.Name = "daireIdDataGridViewTextBoxColumn";
            // 
            // uyeAdSoyadDataGridViewTextBoxColumn
            // 
            this.uyeAdSoyadDataGridViewTextBoxColumn.DataPropertyName = "UyeAdSoyad";
            this.uyeAdSoyadDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.uyeAdSoyadDataGridViewTextBoxColumn.HeaderText = "UyeAdSoyad";
            this.uyeAdSoyadDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.uyeAdSoyadDataGridViewTextBoxColumn.Name = "uyeAdSoyadDataGridViewTextBoxColumn";
            // 
            // aidatTurIdDataGridViewTextBoxColumn
            // 
            this.aidatTurIdDataGridViewTextBoxColumn.DataPropertyName = "AidatTurId";
            this.aidatTurIdDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.aidatTurIdDataGridViewTextBoxColumn.HeaderText = "AidatTurId";
            this.aidatTurIdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.aidatTurIdDataGridViewTextBoxColumn.Name = "aidatTurIdDataGridViewTextBoxColumn";
            // 
            // telefonDataGridViewTextBoxColumn
            // 
            this.telefonDataGridViewTextBoxColumn.DataPropertyName = "Telefon";
            this.telefonDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.telefonDataGridViewTextBoxColumn.HeaderText = "Telefon";
            this.telefonDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.telefonDataGridViewTextBoxColumn.Name = "telefonDataGridViewTextBoxColumn";
            // 
            // ılkTarihDataGridViewTextBoxColumn
            // 
            this.ılkTarihDataGridViewTextBoxColumn.DataPropertyName = "IlkTarih";
            this.ılkTarihDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.ılkTarihDataGridViewTextBoxColumn.HeaderText = "IlkTarih";
            this.ılkTarihDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ılkTarihDataGridViewTextBoxColumn.Name = "ılkTarihDataGridViewTextBoxColumn";
            // 
            // sonTarihDataGridViewTextBoxColumn
            // 
            this.sonTarihDataGridViewTextBoxColumn.DataPropertyName = "SonTarih";
            this.sonTarihDataGridViewTextBoxColumn.FillWeight = 111.7099F;
            this.sonTarihDataGridViewTextBoxColumn.HeaderText = "SonTarih";
            this.sonTarihDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sonTarihDataGridViewTextBoxColumn.Name = "sonTarihDataGridViewTextBoxColumn";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1610, 808);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.siteYonetimDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uyelerBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private SiteYonetimDataSet siteYonetimDataSet;
        private System.Windows.Forms.BindingSource uyelerBindingSource;
        private SiteYonetimDataSetTableAdapters.UyelerTableAdapter uyelerTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ıdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kategoriIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn daireIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uyeAdSoyadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aidatTurIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telefonDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ılkTarihDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sonTarihDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
    }
}

