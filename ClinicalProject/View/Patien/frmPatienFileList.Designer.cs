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
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttn_Duzenle = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.m_checkDateFilter = new System.Windows.Forms.CheckBox();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.m_txtSearchName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.m_txtSearchSurname = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 143);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 300);
            this.panel3.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bttn_Duzenle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 443);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 66);
            this.panel2.TabIndex = 7;
            // 
            // bttn_Duzenle
            // 
            this.bttn_Duzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttn_Duzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.bttn_Duzenle.Location = new System.Drawing.Point(661, 0);
            this.bttn_Duzenle.Margin = new System.Windows.Forms.Padding(4);
            this.bttn_Duzenle.Name = "bttn_Duzenle";
            this.bttn_Duzenle.Size = new System.Drawing.Size(139, 66);
            this.bttn_Duzenle.TabIndex = 18;
            this.bttn_Duzenle.TabStop = false;
            this.bttn_Duzenle.Text = "Hasta Dosyası Düzenle";
            this.bttn_Duzenle.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 143);
            this.panel1.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_checkDateFilter);
            this.groupBox1.Controls.Add(this.dtp_BeginTime);
            this.groupBox1.Controls.Add(this.dtp_EndTime);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.btn_ExceldeAc);
            this.groupBox1.Controls.Add(this.btn_Listele);
            this.groupBox1.Controls.Add(this.btn_Temizle);
            this.groupBox1.Controls.Add(this.m_txtSearchName);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.m_txtSearchSurname);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(760, 143);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Bilgileri";
            // 
            // m_checkDateFilter
            // 
            this.m_checkDateFilter.AutoSize = true;
            this.m_checkDateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_checkDateFilter.Location = new System.Drawing.Point(354, 28);
            this.m_checkDateFilter.Name = "m_checkDateFilter";
            this.m_checkDateFilter.Size = new System.Drawing.Size(176, 24);
            this.m_checkDateFilter.TabIndex = 54;
            this.m_checkDateFilter.Text = "Tarihe Göre Filtrele";
            this.m_checkDateFilter.UseVisualStyleBackColor = true;
            // 
            // dtp_BeginTime
            // 
            this.dtp_BeginTime.Enabled = false;
            this.dtp_BeginTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_BeginTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BeginTime.Location = new System.Drawing.Point(354, 55);
            this.dtp_BeginTime.Name = "dtp_BeginTime";
            this.dtp_BeginTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_BeginTime.TabIndex = 51;
            // 
            // dtp_EndTime
            // 
            this.dtp_EndTime.Enabled = false;
            this.dtp_EndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndTime.Location = new System.Drawing.Point(469, 55);
            this.dtp_EndTime.Name = "dtp_EndTime";
            this.dtp_EndTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_EndTime.TabIndex = 53;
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
            // 
            // btn_ExceldeAc
            // 
            this.btn_ExceldeAc.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ExceldeAc.ForeColor = System.Drawing.Color.Black;
            this.btn_ExceldeAc.Location = new System.Drawing.Point(372, 94);
            this.btn_ExceldeAc.Margin = new System.Windows.Forms.Padding(4);
            this.btn_ExceldeAc.Name = "btn_ExceldeAc";
            this.btn_ExceldeAc.Size = new System.Drawing.Size(147, 38);
            this.btn_ExceldeAc.TabIndex = 50;
            this.btn_ExceldeAc.Text = "Excele Çevir";
            this.btn_ExceldeAc.UseVisualStyleBackColor = true;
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
            // 
            // m_txtSearchName
            // 
            this.m_txtSearchName.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtSearchName.Location = new System.Drawing.Point(62, 22);
            this.m_txtSearchName.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtSearchName.Name = "m_txtSearchName";
            this.m_txtSearchName.Size = new System.Drawing.Size(179, 28);
            this.m_txtSearchName.TabIndex = 48;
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
            // m_txtSearchSurname
            // 
            this.m_txtSearchSurname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtSearchSurname.Location = new System.Drawing.Point(62, 54);
            this.m_txtSearchSurname.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtSearchSurname.Name = "m_txtSearchSurname";
            this.m_txtSearchSurname.Size = new System.Drawing.Size(179, 28);
            this.m_txtSearchSurname.TabIndex = 49;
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
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(800, 300);
            this.dataGridView1.TabIndex = 0;
            // 
            // frmPatienFileList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 509);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmPatienFileList";
            this.Text = "frmPatienFileList";
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox m_checkDateFilter;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.TextBox m_txtSearchName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox m_txtSearchSurname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button bttn_Duzenle;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}