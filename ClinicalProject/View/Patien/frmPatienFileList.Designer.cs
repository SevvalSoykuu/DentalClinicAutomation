namespace ClinicalProject.View.Patien
{
    partial class frmPatienFileList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPatienFileList));
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttn_Duzenle = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.bttnExit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.checkDeleted = new System.Windows.Forms.CheckBox();
            this.checkDateFilter = new System.Windows.Forms.CheckBox();
            this.bttn_HastaEkle = new System.Windows.Forms.Button();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.bttn_ExceldeAc = new System.Windows.Forms.Button();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchSurname = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 143);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(878, 345);
            this.panel3.TabIndex = 8;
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
            this.dataGridView1.Size = new System.Drawing.Size(878, 345);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bttn_Duzenle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 488);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(878, 66);
            this.panel2.TabIndex = 7;
            // 
            // bttn_Duzenle
            // 
            this.bttn_Duzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttn_Duzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.bttn_Duzenle.Location = new System.Drawing.Point(681, 0);
            this.bttn_Duzenle.Margin = new System.Windows.Forms.Padding(4);
            this.bttn_Duzenle.Name = "bttn_Duzenle";
            this.bttn_Duzenle.Size = new System.Drawing.Size(197, 66);
            this.bttn_Duzenle.TabIndex = 18;
            this.bttn_Duzenle.TabStop = false;
            this.bttn_Duzenle.Text = "Hasta Dosyası Düzenle";
            this.bttn_Duzenle.UseVisualStyleBackColor = true;
            this.bttn_Duzenle.Click += new System.EventHandler(this.bttn_Duzenle_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(878, 143);
            this.panel1.TabIndex = 6;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.bttnExit);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(787, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(91, 31);
            this.panel4.TabIndex = 18;
            // 
            // bttnExit
            // 
            this.bttnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttnExit.Image = ((System.Drawing.Image)(resources.GetObject("bttnExit.Image")));
            this.bttnExit.Location = new System.Drawing.Point(55, 0);
            this.bttnExit.Name = "bttnExit";
            this.bttnExit.Size = new System.Drawing.Size(36, 31);
            this.bttnExit.TabIndex = 16;
            this.bttnExit.UseVisualStyleBackColor = true;
            this.bttnExit.Click += new System.EventHandler(this.bttnExit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.checkDeleted);
            this.groupBox1.Controls.Add(this.checkDateFilter);
            this.groupBox1.Controls.Add(this.bttn_HastaEkle);
            this.groupBox1.Controls.Add(this.dtp_BeginTime);
            this.groupBox1.Controls.Add(this.dtp_EndTime);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.bttn_ExceldeAc);
            this.groupBox1.Controls.Add(this.btn_Listele);
            this.groupBox1.Controls.Add(this.btn_Temizle);
            this.groupBox1.Controls.Add(this.txtSearchName);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtSearchSurname);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(787, 143);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Bilgileri";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Right;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(704, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 18);
            this.label1.TabIndex = 58;
            this.label1.Text = "Hasta Ekle";
            // 
            // checkDeleted
            // 
            this.checkDeleted.AutoSize = true;
            this.checkDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkDeleted.Location = new System.Drawing.Point(593, 62);
            this.checkDeleted.Name = "checkDeleted";
            this.checkDeleted.Size = new System.Drawing.Size(100, 24);
            this.checkDeleted.TabIndex = 57;
            this.checkDeleted.Text = "Silinenler";
            this.checkDeleted.UseVisualStyleBackColor = true;
            this.checkDeleted.CheckedChanged += new System.EventHandler(this.checkDeleted_CheckedChanged);
            // 
            // checkDateFilter
            // 
            this.checkDateFilter.AutoSize = true;
            this.checkDateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkDateFilter.Location = new System.Drawing.Point(354, 28);
            this.checkDateFilter.Name = "checkDateFilter";
            this.checkDateFilter.Size = new System.Drawing.Size(176, 24);
            this.checkDateFilter.TabIndex = 54;
            this.checkDateFilter.Text = "Tarihe Göre Filtrele";
            this.checkDateFilter.UseVisualStyleBackColor = true;
            this.checkDateFilter.CheckedChanged += new System.EventHandler(this.m_checkDateFilter_CheckedChanged);
            // 
            // bttn_HastaEkle
            // 
            this.bttn_HastaEkle.Image = ((System.Drawing.Image)(resources.GetObject("bttn_HastaEkle.Image")));
            this.bttn_HastaEkle.Location = new System.Drawing.Point(718, 39);
            this.bttn_HastaEkle.Name = "bttn_HastaEkle";
            this.bttn_HastaEkle.Size = new System.Drawing.Size(54, 35);
            this.bttn_HastaEkle.TabIndex = 17;
            this.bttn_HastaEkle.UseVisualStyleBackColor = true;
            this.bttn_HastaEkle.Click += new System.EventHandler(this.bttn_HastaEkle_Click);
            // 
            // dtp_BeginTime
            // 
            this.dtp_BeginTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_BeginTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BeginTime.Location = new System.Drawing.Point(354, 55);
            this.dtp_BeginTime.Name = "dtp_BeginTime";
            this.dtp_BeginTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_BeginTime.TabIndex = 51;
            this.dtp_BeginTime.Visible = false;
            // 
            // dtp_EndTime
            // 
            this.dtp_EndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndTime.Location = new System.Drawing.Point(469, 55);
            this.dtp_EndTime.Name = "dtp_EndTime";
            this.dtp_EndTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_EndTime.TabIndex = 53;
            this.dtp_EndTime.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(247, 59);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(93, 20);
            this.label13.TabIndex = 52;
            this.label13.Text = "Kayıt Tarihi";
            this.label13.Visible = false;
            // 
            // bttn_ExceldeAc
            // 
            this.bttn_ExceldeAc.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_ExceldeAc.ForeColor = System.Drawing.Color.Black;
            this.bttn_ExceldeAc.Location = new System.Drawing.Point(372, 94);
            this.bttn_ExceldeAc.Margin = new System.Windows.Forms.Padding(4);
            this.bttn_ExceldeAc.Name = "bttn_ExceldeAc";
            this.bttn_ExceldeAc.Size = new System.Drawing.Size(147, 38);
            this.bttn_ExceldeAc.TabIndex = 50;
            this.bttn_ExceldeAc.Text = "Excele Çevir";
            this.bttn_ExceldeAc.UseVisualStyleBackColor = true;
            this.bttn_ExceldeAc.Click += new System.EventHandler(this.bttn_ExceldeAc_Click);
            // 
            // btn_Listele
            // 
            this.btn_Listele.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Listele.ForeColor = System.Drawing.Color.Black;
            this.btn_Listele.Location = new System.Drawing.Point(62, 94);
            this.btn_Listele.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Listele.Name = "btn_Listele";
            this.btn_Listele.Size = new System.Drawing.Size(147, 38);
            this.btn_Listele.TabIndex = 44;
            this.btn_Listele.Text = "Listele";
            this.btn_Listele.UseVisualStyleBackColor = true;
            this.btn_Listele.Click += new System.EventHandler(this.btn_Listele_Click);
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Temizle.ForeColor = System.Drawing.Color.Black;
            this.btn_Temizle.Location = new System.Drawing.Point(217, 94);
            this.btn_Temizle.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(147, 38);
            this.btn_Temizle.TabIndex = 45;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = true;
            this.btn_Temizle.Click += new System.EventHandler(this.btn_Temizle_Click);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSearchName.Location = new System.Drawing.Point(62, 22);
            this.txtSearchName.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(179, 28);
            this.txtSearchName.TabIndex = 48;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(28, 24);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 21);
            this.label8.TabIndex = 46;
            this.label8.Text = "Ad";
            // 
            // txtSearchSurname
            // 
            this.txtSearchSurname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSearchSurname.Location = new System.Drawing.Point(62, 54);
            this.txtSearchSurname.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearchSurname.Name = "txtSearchSurname";
            this.txtSearchSurname.Size = new System.Drawing.Size(179, 28);
            this.txtSearchSurname.TabIndex = 49;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(4, 58);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 21);
            this.label9.TabIndex = 47;
            this.label9.Text = "Soyad";
            // 
            // frmPatienFileList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 554);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPatienFileList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Dosya Listesi Sayfası";
            this.Load += new System.EventHandler(this.frmPatienFileList_Load);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkDateFilter;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button bttn_ExceldeAc;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSearchSurname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button bttn_Duzenle;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.CheckBox checkDeleted;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button bttnExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bttn_HastaEkle;
    }
}