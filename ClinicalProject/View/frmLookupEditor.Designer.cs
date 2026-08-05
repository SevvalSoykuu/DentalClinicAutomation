namespace ClinicalProject.View
{
    partial class frmLookupEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLookupEditor));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.m_checkDeleted = new System.Windows.Forms.CheckBox();
            this.btn_Kaydet = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.txt_Deger = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.col_Guncelle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.clmn_Durum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Ad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SilGeriYukle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.btn_Temizle);
            this.panel1.Controls.Add(this.m_checkDeleted);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(559, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(144, 439);
            this.panel1.TabIndex = 0;
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Temizle.ForeColor = System.Drawing.Color.Black;
            this.btn_Temizle.Location = new System.Drawing.Point(11, 387);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(130, 40);
            this.btn_Temizle.TabIndex = 41;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = true;
            this.btn_Temizle.Click += new System.EventHandler(this.btn_Temizle_Click_1);
            // 
            // m_checkDeleted
            // 
            this.m_checkDeleted.AutoSize = true;
            this.m_checkDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_checkDeleted.Location = new System.Drawing.Point(6, 6);
            this.m_checkDeleted.Name = "m_checkDeleted";
            this.m_checkDeleted.Size = new System.Drawing.Size(100, 24);
            this.m_checkDeleted.TabIndex = 45;
            this.m_checkDeleted.Text = "Silinenler";
            this.m_checkDeleted.UseVisualStyleBackColor = true;
            this.m_checkDeleted.CheckedChanged += new System.EventHandler(this.m_checkDeleted_CheckedChanged);
            // 
            // btn_Kaydet
            // 
            this.btn_Kaydet.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Kaydet.ForeColor = System.Drawing.Color.Black;
            this.btn_Kaydet.Location = new System.Drawing.Point(333, 44);
            this.btn_Kaydet.Name = "btn_Kaydet";
            this.btn_Kaydet.Size = new System.Drawing.Size(130, 40);
            this.btn_Kaydet.TabIndex = 40;
            this.btn_Kaydet.Text = "Kaydet";
            this.btn_Kaydet.UseVisualStyleBackColor = true;
            this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click_1);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lbl_Baslik);
            this.panel2.Controls.Add(this.txt_Id);
            this.panel2.Controls.Add(this.btn_Kaydet);
            this.panel2.Controls.Add(this.txt_Deger);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 340);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(559, 99);
            this.panel2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 16);
            this.label1.TabIndex = 47;
            this.label1.Text = "Id";
            this.label1.Visible = false;
            // 
            // lbl_Baslik
            // 
            this.lbl_Baslik.AutoSize = true;
            this.lbl_Baslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Baslik.Location = new System.Drawing.Point(21, 14);
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Size = new System.Drawing.Size(53, 20);
            this.lbl_Baslik.TabIndex = 1;
            this.lbl_Baslik.Text = "label1";
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(30, 65);
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.Size = new System.Drawing.Size(51, 22);
            this.txt_Id.TabIndex = 46;
            this.txt_Id.Visible = false;
            // 
            // txt_Deger
            // 
            this.txt_Deger.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_Deger.Location = new System.Drawing.Point(231, 11);
            this.txt_Deger.Name = "txt_Deger";
            this.txt_Deger.Size = new System.Drawing.Size(232, 27);
            this.txt_Deger.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Guncelle,
            this.clmn_Durum,
            this.col_Ad,
            this.col_Id,
            this.col_SilGeriYukle});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(559, 340);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick_1);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // col_Guncelle
            // 
            this.col_Guncelle.HeaderText = "Güncelle";
            this.col_Guncelle.MinimumWidth = 6;
            this.col_Guncelle.Name = "col_Guncelle";
            this.col_Guncelle.Width = 125;
            // 
            // clmn_Durum
            // 
            this.clmn_Durum.HeaderText = "Durum";
            this.clmn_Durum.MinimumWidth = 6;
            this.clmn_Durum.Name = "clmn_Durum";
            this.clmn_Durum.Visible = false;
            this.clmn_Durum.Width = 125;
            // 
            // col_Ad
            // 
            this.col_Ad.HeaderText = "Ad";
            this.col_Ad.MinimumWidth = 6;
            this.col_Ad.Name = "col_Ad";
            this.col_Ad.Width = 125;
            // 
            // col_Id
            // 
            this.col_Id.HeaderText = "id";
            this.col_Id.MinimumWidth = 6;
            this.col_Id.Name = "col_Id";
            this.col_Id.Visible = false;
            this.col_Id.Width = 125;
            // 
            // col_SilGeriYukle
            // 
            this.col_SilGeriYukle.HeaderText = "Sil";
            this.col_SilGeriYukle.MinimumWidth = 6;
            this.col_SilGeriYukle.Name = "col_SilGeriYukle";
            this.col_SilGeriYukle.ReadOnly = true;
            this.col_SilGeriYukle.Width = 125;
            // 
            // frmLookupEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(703, 439);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLookupEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmLookupEditor_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_Kaydet;
        private System.Windows.Forms.TextBox txt_Deger;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.CheckBox m_checkDeleted;
        private System.Windows.Forms.DataGridViewButtonColumn col_Guncelle;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmn_Durum;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Ad;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Id;
        private System.Windows.Forms.DataGridViewButtonColumn col_SilGeriYukle;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.Label label1;
    }
}