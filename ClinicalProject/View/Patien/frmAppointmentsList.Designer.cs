namespace ClinicalProject.View.Patien
{
    partial class frmAppointmentsList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppointmentsList));
            this.label2 = new System.Windows.Forms.Label();
            this.btn_EditPatienAppointment = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_CreateFile = new System.Windows.Forms.Button();
            this.btn_AddAppointment = new System.Windows.Forms.Button();
            this.lbl_InsertDate = new System.Windows.Forms.Label();
            this.check_InsertDate = new System.Windows.Forms.CheckBox();
            this.dtp_StartInsertTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndInsertTime = new System.Windows.Forms.DateTimePicker();
            this.check_Deleted = new System.Windows.Forms.CheckBox();
            this.check_DateFilter = new System.Windows.Forms.CheckBox();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.lbl_DateTime = new System.Windows.Forms.Label();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.btn_List = new System.Windows.Forms.Button();
            this.btn_Clean = new System.Windows.Forms.Button();
            this.txt_SearchName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_SearchSurname = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 18);
            this.label2.TabIndex = 19;
            this.label2.Text = "Randevu Listesi";
            // 
            // btn_EditPatienAppointment
            // 
            this.btn_EditPatienAppointment.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_EditPatienAppointment.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_EditPatienAppointment.ForeColor = System.Drawing.Color.Black;
            this.btn_EditPatienAppointment.Location = new System.Drawing.Point(1150, 0);
            this.btn_EditPatienAppointment.Margin = new System.Windows.Forms.Padding(4);
            this.btn_EditPatienAppointment.Name = "btn_EditPatienAppointment";
            this.btn_EditPatienAppointment.Size = new System.Drawing.Size(217, 59);
            this.btn_EditPatienAppointment.TabIndex = 18;
            this.btn_EditPatienAppointment.TabStop = false;
            this.btn_EditPatienAppointment.Text = "Hasta Randevusunu Düzenle";
            this.btn_EditPatienAppointment.UseVisualStyleBackColor = true;
            this.btn_EditPatienAppointment.Click += new System.EventHandler(this.btn_EditPatienAppointment_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_Delete);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btn_EditPatienAppointment);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 702);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1367, 59);
            this.panel2.TabIndex = 10;
            // 
            // btn_Delete
            // 
            this.btn_Delete.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Delete.Image = global::ClinicalProject.Properties.Resources.delete_30dp_000000_FILL0_wght400_GRAD0_opsz24;
            this.btn_Delete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Delete.Location = new System.Drawing.Point(1047, 0);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(103, 59);
            this.btn_Delete.TabIndex = 54;
            this.btn_Delete.Text = "Sil";
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_CreateFile);
            this.groupBox1.Controls.Add(this.btn_AddAppointment);
            this.groupBox1.Controls.Add(this.lbl_InsertDate);
            this.groupBox1.Controls.Add(this.check_InsertDate);
            this.groupBox1.Controls.Add(this.dtp_StartInsertTime);
            this.groupBox1.Controls.Add(this.dtp_EndInsertTime);
            this.groupBox1.Controls.Add(this.check_Deleted);
            this.groupBox1.Controls.Add(this.check_DateFilter);
            this.groupBox1.Controls.Add(this.dtp_BeginTime);
            this.groupBox1.Controls.Add(this.dtp_EndTime);
            this.groupBox1.Controls.Add(this.lbl_DateTime);
            this.groupBox1.Controls.Add(this.btn_ExceldeAc);
            this.groupBox1.Controls.Add(this.btn_List);
            this.groupBox1.Controls.Add(this.btn_Clean);
            this.groupBox1.Controls.Add(this.txt_SearchName);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_SearchSurname);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1189, 152);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Listeleme";
            // 
            // btn_CreateFile
            // 
            this.btn_CreateFile.BackColor = System.Drawing.Color.White;
            this.btn_CreateFile.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_CreateFile.ForeColor = System.Drawing.Color.Black;
            this.btn_CreateFile.Location = new System.Drawing.Point(682, 94);
            this.btn_CreateFile.Margin = new System.Windows.Forms.Padding(4);
            this.btn_CreateFile.Name = "btn_CreateFile";
            this.btn_CreateFile.Size = new System.Drawing.Size(147, 38);
            this.btn_CreateFile.TabIndex = 63;
            this.btn_CreateFile.Text = "Dosya Oluştur";
            this.btn_CreateFile.UseVisualStyleBackColor = false;
            this.btn_CreateFile.Click += new System.EventHandler(this.btn_CreateFile_Click);
            // 
            // btn_AddAppointment
            // 
            this.btn_AddAppointment.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_AddAppointment.ForeColor = System.Drawing.Color.Black;
            this.btn_AddAppointment.Location = new System.Drawing.Point(527, 94);
            this.btn_AddAppointment.Margin = new System.Windows.Forms.Padding(4);
            this.btn_AddAppointment.Name = "btn_AddAppointment";
            this.btn_AddAppointment.Size = new System.Drawing.Size(147, 38);
            this.btn_AddAppointment.TabIndex = 62;
            this.btn_AddAppointment.Text = "Randevu Ekle";
            this.btn_AddAppointment.UseVisualStyleBackColor = true;
            this.btn_AddAppointment.Click += new System.EventHandler(this.btn_AddAppointment_Click);
            // 
            // lbl_InsertDate
            // 
            this.lbl_InsertDate.AutoSize = true;
            this.lbl_InsertDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_InsertDate.ForeColor = System.Drawing.Color.Black;
            this.lbl_InsertDate.Location = new System.Drawing.Point(713, 58);
            this.lbl_InsertDate.Name = "lbl_InsertDate";
            this.lbl_InsertDate.Size = new System.Drawing.Size(93, 20);
            this.lbl_InsertDate.TabIndex = 61;
            this.lbl_InsertDate.Text = "Kayıt Tarihi";
            this.lbl_InsertDate.Visible = false;
            // 
            // check_InsertDate
            // 
            this.check_InsertDate.AutoSize = true;
            this.check_InsertDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_InsertDate.Location = new System.Drawing.Point(724, 19);
            this.check_InsertDate.Name = "check_InsertDate";
            this.check_InsertDate.Size = new System.Drawing.Size(231, 24);
            this.check_InsertDate.TabIndex = 60;
            this.check_InsertDate.Text = "Kayıt Tarihine Göre Filtrele";
            this.check_InsertDate.UseVisualStyleBackColor = true;
            this.check_InsertDate.CheckedChanged += new System.EventHandler(this.check_InsertDate_CheckedChanged);
            // 
            // dtp_StartInsertTime
            // 
            this.dtp_StartInsertTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_StartInsertTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_StartInsertTime.Location = new System.Drawing.Point(819, 55);
            this.dtp_StartInsertTime.Name = "dtp_StartInsertTime";
            this.dtp_StartInsertTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_StartInsertTime.TabIndex = 58;
            this.dtp_StartInsertTime.Visible = false;
            // 
            // dtp_EndInsertTime
            // 
            this.dtp_EndInsertTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndInsertTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndInsertTime.Location = new System.Drawing.Point(934, 55);
            this.dtp_EndInsertTime.Name = "dtp_EndInsertTime";
            this.dtp_EndInsertTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_EndInsertTime.TabIndex = 59;
            this.dtp_EndInsertTime.Visible = false;
            // 
            // check_Deleted
            // 
            this.check_Deleted.AutoSize = true;
            this.check_Deleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_Deleted.Location = new System.Drawing.Point(269, 19);
            this.check_Deleted.Name = "check_Deleted";
            this.check_Deleted.Size = new System.Drawing.Size(100, 24);
            this.check_Deleted.TabIndex = 57;
            this.check_Deleted.Text = "Silinenler";
            this.check_Deleted.UseVisualStyleBackColor = true;
            this.check_Deleted.CheckedChanged += new System.EventHandler(this.check_Deleted_CheckedChanged);
            // 
            // check_DateFilter
            // 
            this.check_DateFilter.AutoSize = true;
            this.check_DateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_DateFilter.Location = new System.Drawing.Point(390, 19);
            this.check_DateFilter.Name = "check_DateFilter";
            this.check_DateFilter.Size = new System.Drawing.Size(259, 24);
            this.check_DateFilter.TabIndex = 54;
            this.check_DateFilter.Text = "Randevu Tarihine Göre Filtrele";
            this.check_DateFilter.UseVisualStyleBackColor = true;
            this.check_DateFilter.CheckedChanged += new System.EventHandler(this.check_DateFilter_CheckedChanged);
            // 
            // dtp_BeginTime
            // 
            this.dtp_BeginTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_BeginTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BeginTime.Location = new System.Drawing.Point(395, 55);
            this.dtp_BeginTime.Name = "dtp_BeginTime";
            this.dtp_BeginTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_BeginTime.TabIndex = 51;
            this.dtp_BeginTime.Visible = false;
            // 
            // dtp_EndTime
            // 
            this.dtp_EndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndTime.Location = new System.Drawing.Point(510, 55);
            this.dtp_EndTime.Name = "dtp_EndTime";
            this.dtp_EndTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_EndTime.TabIndex = 53;
            this.dtp_EndTime.Visible = false;
            // 
            // lbl_DateTime
            // 
            this.lbl_DateTime.AutoSize = true;
            this.lbl_DateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_DateTime.ForeColor = System.Drawing.Color.Black;
            this.lbl_DateTime.Location = new System.Drawing.Point(264, 58);
            this.lbl_DateTime.Name = "lbl_DateTime";
            this.lbl_DateTime.Size = new System.Drawing.Size(121, 20);
            this.lbl_DateTime.TabIndex = 52;
            this.lbl_DateTime.Text = "Randevu Tarihi";
            this.lbl_DateTime.Visible = false;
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
            this.btn_ExceldeAc.Click += new System.EventHandler(this.btn_ExceldeAc_Click);
            // 
            // btn_List
            // 
            this.btn_List.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_List.ForeColor = System.Drawing.Color.Black;
            this.btn_List.Location = new System.Drawing.Point(62, 94);
            this.btn_List.Margin = new System.Windows.Forms.Padding(4);
            this.btn_List.Name = "btn_List";
            this.btn_List.Size = new System.Drawing.Size(147, 38);
            this.btn_List.TabIndex = 44;
            this.btn_List.Text = "Listele";
            this.btn_List.UseVisualStyleBackColor = true;
            this.btn_List.Click += new System.EventHandler(this.btn_List_Click);
            // 
            // btn_Clean
            // 
            this.btn_Clean.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Clean.ForeColor = System.Drawing.Color.Black;
            this.btn_Clean.Location = new System.Drawing.Point(217, 94);
            this.btn_Clean.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Clean.Name = "btn_Clean";
            this.btn_Clean.Size = new System.Drawing.Size(147, 38);
            this.btn_Clean.TabIndex = 45;
            this.btn_Clean.Text = "Temizle";
            this.btn_Clean.UseVisualStyleBackColor = true;
            this.btn_Clean.Click += new System.EventHandler(this.btn_Clean_Click);
            // 
            // txt_SearchName
            // 
            this.txt_SearchName.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_SearchName.Location = new System.Drawing.Point(62, 22);
            this.txt_SearchName.Margin = new System.Windows.Forms.Padding(4);
            this.txt_SearchName.Name = "txt_SearchName";
            this.txt_SearchName.Size = new System.Drawing.Size(179, 28);
            this.txt_SearchName.TabIndex = 48;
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
            // txt_SearchSurname
            // 
            this.txt_SearchSurname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_SearchSurname.Location = new System.Drawing.Point(62, 54);
            this.txt_SearchSurname.Margin = new System.Windows.Forms.Padding(4);
            this.txt_SearchSurname.Name = "txt_SearchSurname";
            this.txt_SearchSurname.Size = new System.Drawing.Size(179, 28);
            this.txt_SearchSurname.TabIndex = 49;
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
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_Exit);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(1189, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(178, 31);
            this.panel4.TabIndex = 18;
            // 
            // btn_Exit
            // 
            this.btn_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.Location = new System.Drawing.Point(142, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(36, 31);
            this.btn_Exit.TabIndex = 16;
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 152);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1367, 550);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1367, 702);
            this.panel1.TabIndex = 11;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1367, 152);
            this.panel3.TabIndex = 0;
            // 
            // frmAppointmentsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1367, 761);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAppointmentsList";
            this.Text = "Randevu Listesi";
            this.Load += new System.EventHandler(this.frmAppointmentsList_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_EditPatienAppointment;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox check_Deleted;
        private System.Windows.Forms.CheckBox check_DateFilter;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Label lbl_DateTime;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.Button btn_List;
        private System.Windows.Forms.Button btn_Clean;
        private System.Windows.Forms.TextBox txt_SearchName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_SearchSurname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Label lbl_InsertDate;
        private System.Windows.Forms.CheckBox check_InsertDate;
        private System.Windows.Forms.DateTimePicker dtp_StartInsertTime;
        private System.Windows.Forms.DateTimePicker dtp_EndInsertTime;
        private System.Windows.Forms.Button btn_AddAppointment;
        private System.Windows.Forms.Button btn_CreateFile;
    }
}