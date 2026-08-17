namespace ClinicalProject.View.Definition
{
    partial class frmCityDesign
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCityDesign));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.m_checkDeleted = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttn_IlceleriDuzenle = new System.Windows.Forms.Button();
            this.btn_Duzenle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Baslik = new System.Windows.Forms.Label();
            this.txt_Id = new System.Windows.Forms.TextBox();
            this.txt_Deger = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.bttnExit = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.btn_Temizle);
            this.panel1.Controls.Add(this.m_checkDeleted);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(551, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(152, 439);
            this.panel1.TabIndex = 0;
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Temizle.ForeColor = System.Drawing.Color.Black;
            this.btn_Temizle.Location = new System.Drawing.Point(11, 384);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(130, 40);
            this.btn_Temizle.TabIndex = 50;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = true;
            // 
            // m_checkDeleted
            // 
            this.m_checkDeleted.AutoSize = true;
            this.m_checkDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_checkDeleted.Location = new System.Drawing.Point(11, 40);
            this.m_checkDeleted.Name = "m_checkDeleted";
            this.m_checkDeleted.Size = new System.Drawing.Size(100, 24);
            this.m_checkDeleted.TabIndex = 49;
            this.m_checkDeleted.Text = "Silinenler";
            this.m_checkDeleted.UseVisualStyleBackColor = true;
            this.m_checkDeleted.CheckedChanged += new System.EventHandler(this.m_checkDeleted_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bttn_IlceleriDuzenle);
            this.panel2.Controls.Add(this.btn_Duzenle);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lbl_Baslik);
            this.panel2.Controls.Add(this.txt_Id);
            this.panel2.Controls.Add(this.txt_Deger);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 339);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(551, 100);
            this.panel2.TabIndex = 1;
            // 
            // bttn_IlceleriDuzenle
            // 
            this.bttn_IlceleriDuzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_IlceleriDuzenle.ForeColor = System.Drawing.Color.Black;
            this.bttn_IlceleriDuzenle.Location = new System.Drawing.Point(198, 45);
            this.bttn_IlceleriDuzenle.Name = "bttn_IlceleriDuzenle";
            this.bttn_IlceleriDuzenle.Size = new System.Drawing.Size(148, 40);
            this.bttn_IlceleriDuzenle.TabIndex = 61;
            this.bttn_IlceleriDuzenle.Text = "İlçeleri Düzenle";
            this.bttn_IlceleriDuzenle.UseVisualStyleBackColor = true;
            this.bttn_IlceleriDuzenle.Click += new System.EventHandler(this.bttn_IlceleriDuzenle_Click);
            // 
            // btn_Duzenle
            // 
            this.btn_Duzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.btn_Duzenle.Location = new System.Drawing.Point(62, 45);
            this.btn_Duzenle.Name = "btn_Duzenle";
            this.btn_Duzenle.Size = new System.Drawing.Size(130, 40);
            this.btn_Duzenle.TabIndex = 57;
            this.btn_Duzenle.Text = "Düzenle";
            this.btn_Duzenle.UseVisualStyleBackColor = true;
            this.btn_Duzenle.Click += new System.EventHandler(this.btn_Duzenle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(473, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 16);
            this.label1.TabIndex = 60;
            this.label1.Text = "Id";
            this.label1.Visible = false;
            // 
            // lbl_Baslik
            // 
            this.lbl_Baslik.AutoSize = true;
            this.lbl_Baslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Baslik.Location = new System.Drawing.Point(8, 10);
            this.lbl_Baslik.Name = "lbl_Baslik";
            this.lbl_Baslik.Size = new System.Drawing.Size(48, 20);
            this.lbl_Baslik.TabIndex = 58;
            this.lbl_Baslik.Text = "Şehir";
            // 
            // txt_Id
            // 
            this.txt_Id.Location = new System.Drawing.Point(497, 3);
            this.txt_Id.Name = "txt_Id";
            this.txt_Id.Size = new System.Drawing.Size(51, 22);
            this.txt_Id.TabIndex = 59;
            this.txt_Id.Visible = false;
            // 
            // txt_Deger
            // 
            this.txt_Deger.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_Deger.Location = new System.Drawing.Point(62, 7);
            this.txt_Deger.Name = "txt_Deger";
            this.txt_Deger.Size = new System.Drawing.Size(232, 27);
            this.txt_Deger.TabIndex = 56;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(551, 339);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.bttnExit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(152, 31);
            this.panel3.TabIndex = 51;
            // 
            // bttnExit
            // 
            this.bttnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttnExit.Image = ((System.Drawing.Image)(resources.GetObject("bttnExit.Image")));
            this.bttnExit.Location = new System.Drawing.Point(116, 0);
            this.bttnExit.Name = "bttnExit";
            this.bttnExit.Size = new System.Drawing.Size(36, 31);
            this.bttnExit.TabIndex = 16;
            this.bttnExit.UseVisualStyleBackColor = true;
            // 
            // frmCityDesign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(703, 439);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCityDesign";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmCityDesign_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button bttn_IlceleriDuzenle;
        private System.Windows.Forms.Button btn_Duzenle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Baslik;
        private System.Windows.Forms.TextBox txt_Id;
        private System.Windows.Forms.TextBox txt_Deger;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.CheckBox m_checkDeleted;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button bttnExit;
    }
}