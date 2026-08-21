namespace ClinicalProject.View.Patien
{
    partial class frmPatientSelection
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPatientSelection));
            this.label1 = new System.Windows.Forms.Label();
            this.check_Deleted = new System.Windows.Forms.CheckBox();
            this.check_DateFilter = new System.Windows.Forms.CheckBox();
            this.btn_AddPatien = new System.Windows.Forms.Button();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.btn_List = new System.Windows.Forms.Button();
            this.btn_Clean = new System.Windows.Forms.Button();
            this.txt_SearchName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_SearchSurname = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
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
            // check_Deleted
            // 
            this.check_Deleted.AutoSize = true;
            this.check_Deleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_Deleted.Location = new System.Drawing.Point(584, 58);
            this.check_Deleted.Name = "check_Deleted";
            this.check_Deleted.Size = new System.Drawing.Size(100, 24);
            this.check_Deleted.TabIndex = 57;
            this.check_Deleted.Text = "Silinenler";
            this.check_Deleted.UseVisualStyleBackColor = true;
            // 
            // check_DateFilter
            // 
            this.check_DateFilter.AutoSize = true;
            this.check_DateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_DateFilter.Location = new System.Drawing.Point(354, 28);
            this.check_DateFilter.Name = "check_DateFilter";
            this.check_DateFilter.Size = new System.Drawing.Size(176, 24);
            this.check_DateFilter.TabIndex = 54;
            this.check_DateFilter.Text = "Tarihe Göre Filtrele";
            this.check_DateFilter.UseVisualStyleBackColor = true;
            this.check_DateFilter.CheckedChanged += new System.EventHandler(this.check_DateFilter_CheckedChanged);
            // 
            // btn_AddPatien
            // 
            this.btn_AddPatien.Image = ((System.Drawing.Image)(resources.GetObject("btn_AddPatien.Image")));
            this.btn_AddPatien.Location = new System.Drawing.Point(718, 39);
            this.btn_AddPatien.Name = "btn_AddPatien";
            this.btn_AddPatien.Size = new System.Drawing.Size(54, 35);
            this.btn_AddPatien.TabIndex = 17;
            this.btn_AddPatien.UseVisualStyleBackColor = true;
            this.btn_AddPatien.Click += new System.EventHandler(this.btn_AddPatien_Click);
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
            // btn_Exit
            // 
            this.btn_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.Location = new System.Drawing.Point(94, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(36, 31);
            this.btn_Exit.TabIndex = 16;
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_Exit);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(787, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(130, 31);
            this.panel4.TabIndex = 18;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 497);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(917, 37);
            this.panel2.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(917, 143);
            this.panel1.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.check_Deleted);
            this.groupBox1.Controls.Add(this.check_DateFilter);
            this.groupBox1.Controls.Add(this.btn_AddPatien);
            this.groupBox1.Controls.Add(this.dtp_BeginTime);
            this.groupBox1.Controls.Add(this.dtp_EndTime);
            this.groupBox1.Controls.Add(this.label13);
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
            this.groupBox1.Size = new System.Drawing.Size(787, 143);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Bilgileri";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(917, 534);
            this.panel3.TabIndex = 11;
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
            this.dataGridView1.Size = new System.Drawing.Size(917, 534);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // frmPatientSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(917, 534);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPatientSelection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Seçme Ekranı";
            this.Load += new System.EventHandler(this.frmPatientSelection_Load);
            this.panel4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox check_Deleted;
        private System.Windows.Forms.CheckBox check_DateFilter;
        private System.Windows.Forms.Button btn_AddPatien;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.Button btn_List;
        private System.Windows.Forms.Button btn_Clean;
        private System.Windows.Forms.TextBox txt_SearchName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_SearchSurname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}