namespace ClinicalProject.View
{
    partial class frmPatien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPatien));
            this.Kaydet_bttn = new System.Windows.Forms.Button();
            this.m_txtPhone = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.m_txtAdres = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.m_comDistrict = new System.Windows.Forms.ComboBox();
            this.m_comCity = new System.Windows.Forms.ComboBox();
            this.m_txtPatienId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.m_dtBirthDay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.m_txtSurname = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.m_txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.m_txtSearchSurname = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.m_txtSearchName = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttnExit = new System.Windows.Forms.Button();
            this.bttn_Sil = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.m_checkDateFilter = new System.Windows.Forms.CheckBox();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.bttn_Duzenle = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // Kaydet_bttn
            // 
            this.Kaydet_bttn.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Kaydet_bttn.ForeColor = System.Drawing.Color.Black;
            this.Kaydet_bttn.Location = new System.Drawing.Point(112, 408);
            this.Kaydet_bttn.Margin = new System.Windows.Forms.Padding(4);
            this.Kaydet_bttn.Name = "Kaydet_bttn";
            this.Kaydet_bttn.Size = new System.Drawing.Size(130, 40);
            this.Kaydet_bttn.TabIndex = 8;
            this.Kaydet_bttn.Text = "Kaydet";
            this.Kaydet_bttn.UseVisualStyleBackColor = true;
            this.Kaydet_bttn.Click += new System.EventHandler(this.Kaydet_bttn_Click);
            // 
            // m_txtPhone
            // 
            this.m_txtPhone.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtPhone.ForeColor = System.Drawing.Color.Black;
            this.m_txtPhone.Location = new System.Drawing.Point(112, 116);
            this.m_txtPhone.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtPhone.Name = "m_txtPhone";
            this.m_txtPhone.Size = new System.Drawing.Size(305, 28);
            this.m_txtPhone.TabIndex = 3;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(44, 120);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 21);
            this.label10.TabIndex = 15;
            this.label10.Text = "Telefon";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(56, 192);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 21);
            this.label7.TabIndex = 14;
            this.label7.Text = "Adres";
            // 
            // m_txtAdres
            // 
            this.m_txtAdres.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtAdres.ForeColor = System.Drawing.Color.Black;
            this.m_txtAdres.Location = new System.Drawing.Point(112, 188);
            this.m_txtAdres.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtAdres.Multiline = true;
            this.m_txtAdres.Name = "m_txtAdres";
            this.m_txtAdres.Size = new System.Drawing.Size(305, 137);
            this.m_txtAdres.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(73, 374);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 21);
            this.label5.TabIndex = 12;
            this.label5.Text = "İlçe";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(63, 338);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 21);
            this.label6.TabIndex = 11;
            this.label6.Text = "Şehir";
            // 
            // m_comDistrict
            // 
            this.m_comDistrict.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_comDistrict.ForeColor = System.Drawing.Color.Black;
            this.m_comDistrict.FormattingEnabled = true;
            this.m_comDistrict.Location = new System.Drawing.Point(112, 371);
            this.m_comDistrict.Margin = new System.Windows.Forms.Padding(4);
            this.m_comDistrict.Name = "m_comDistrict";
            this.m_comDistrict.Size = new System.Drawing.Size(305, 29);
            this.m_comDistrict.TabIndex = 7;
            // 
            // m_comCity
            // 
            this.m_comCity.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_comCity.ForeColor = System.Drawing.Color.Black;
            this.m_comCity.FormattingEnabled = true;
            this.m_comCity.Location = new System.Drawing.Point(112, 334);
            this.m_comCity.Margin = new System.Windows.Forms.Padding(4);
            this.m_comCity.Name = "m_comCity";
            this.m_comCity.Size = new System.Drawing.Size(305, 29);
            this.m_comCity.TabIndex = 6;
            this.m_comCity.SelectedIndexChanged += new System.EventHandler(this.m_comCity_SelectedIndexChanged_1);
            // 
            // m_txtPatienId
            // 
            this.m_txtPatienId.Enabled = false;
            this.m_txtPatienId.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtPatienId.Location = new System.Drawing.Point(112, 0);
            this.m_txtPatienId.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtPatienId.Name = "m_txtPatienId";
            this.m_txtPatienId.Size = new System.Drawing.Size(74, 28);
            this.m_txtPatienId.TabIndex = 7;
            this.m_txtPatienId.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Enabled = false;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(31, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 21);
            this.label4.TabIndex = 6;
            this.label4.Text = "Hasta No";
            // 
            // m_dtBirthDay
            // 
            this.m_dtBirthDay.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_dtBirthDay.Location = new System.Drawing.Point(112, 152);
            this.m_dtBirthDay.Margin = new System.Windows.Forms.Padding(4);
            this.m_dtBirthDay.Name = "m_dtBirthDay";
            this.m_dtBirthDay.Size = new System.Drawing.Size(305, 28);
            this.m_dtBirthDay.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(-4, 157);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 21);
            this.label3.TabIndex = 4;
            this.label3.Text = "Doğum Tarihi";
            // 
            // m_txtSurname
            // 
            this.m_txtSurname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtSurname.ForeColor = System.Drawing.Color.Black;
            this.m_txtSurname.Location = new System.Drawing.Point(112, 80);
            this.m_txtSurname.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtSurname.Name = "m_txtSurname";
            this.m_txtSurname.Size = new System.Drawing.Size(305, 28);
            this.m_txtSurname.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(43, 84);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "Soyisim";
            // 
            // m_txtName
            // 
            this.m_txtName.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtName.ForeColor = System.Drawing.Color.Black;
            this.m_txtName.Location = new System.Drawing.Point(112, 43);
            this.m_txtName.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtName.Name = "m_txtName";
            this.m_txtName.Size = new System.Drawing.Size(305, 28);
            this.m_txtName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(68, 47);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "İsim";
            // 
            // m_txtSearchSurname
            // 
            this.m_txtSearchSurname.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtSearchSurname.Location = new System.Drawing.Point(105, 40);
            this.m_txtSearchSurname.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtSearchSurname.Name = "m_txtSearchSurname";
            this.m_txtSearchSurname.Size = new System.Drawing.Size(179, 28);
            this.m_txtSearchSurname.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(47, 44);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 21);
            this.label9.TabIndex = 15;
            this.label9.Text = "Soyad";
            // 
            // m_txtSearchName
            // 
            this.m_txtSearchName.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtSearchName.Location = new System.Drawing.Point(105, 8);
            this.m_txtSearchName.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtSearchName.Name = "m_txtSearchName";
            this.m_txtSearchName.Size = new System.Drawing.Size(179, 28);
            this.m_txtSearchName.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(71, 10);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 21);
            this.label8.TabIndex = 15;
            this.label8.Text = "Ad";
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Temizle.ForeColor = System.Drawing.Color.Black;
            this.btn_Temizle.Location = new System.Drawing.Point(260, 80);
            this.btn_Temizle.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(147, 38);
            this.btn_Temizle.TabIndex = 1;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = true;
            this.btn_Temizle.Click += new System.EventHandler(this.btn_Temizle_Click);
            // 
            // btn_Listele
            // 
            this.btn_Listele.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Listele.ForeColor = System.Drawing.Color.Black;
            this.btn_Listele.Location = new System.Drawing.Point(105, 80);
            this.btn_Listele.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Listele.Name = "btn_Listele";
            this.btn_Listele.Size = new System.Drawing.Size(147, 38);
            this.btn_Listele.TabIndex = 0;
            this.btn_Listele.Text = "Listele";
            this.btn_Listele.UseVisualStyleBackColor = true;
            this.btn_Listele.Click += new System.EventHandler(this.btn_Listele_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1008, 471);
            this.dataGridView1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.m_txtAdres);
            this.panel1.Controls.Add(this.Kaydet_bttn);
            this.panel1.Controls.Add(this.m_txtSurname);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.m_txtPhone);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.m_dtBirthDay);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.m_txtName);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.m_comCity);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.m_comDistrict);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(1008, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(440, 663);
            this.panel1.TabIndex = 17;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bttnExit);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.m_txtPatienId);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(440, 31);
            this.panel2.TabIndex = 17;
            // 
            // bttnExit
            // 
            this.bttnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttnExit.Image = ((System.Drawing.Image)(resources.GetObject("bttnExit.Image")));
            this.bttnExit.Location = new System.Drawing.Point(404, 0);
            this.bttnExit.Name = "bttnExit";
            this.bttnExit.Size = new System.Drawing.Size(36, 31);
            this.bttnExit.TabIndex = 16;
            this.bttnExit.UseVisualStyleBackColor = true;
            this.bttnExit.Click += new System.EventHandler(this.bttnExit_Click);
            // 
            // bttn_Sil
            // 
            this.bttn_Sil.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttn_Sil.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_Sil.ForeColor = System.Drawing.Color.Black;
            this.bttn_Sil.Location = new System.Drawing.Point(875, 0);
            this.bttn_Sil.Margin = new System.Windows.Forms.Padding(4);
            this.bttn_Sil.Name = "bttn_Sil";
            this.bttn_Sil.Size = new System.Drawing.Size(133, 63);
            this.bttn_Sil.TabIndex = 16;
            this.bttn_Sil.Text = "Sil";
            this.bttn_Sil.UseVisualStyleBackColor = true;
            this.bttn_Sil.Click += new System.EventHandler(this.bttn_Sil_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.m_checkDateFilter);
            this.panel3.Controls.Add(this.dtp_BeginTime);
            this.panel3.Controls.Add(this.dtp_EndTime);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.btn_ExceldeAc);
            this.panel3.Controls.Add(this.btn_Listele);
            this.panel3.Controls.Add(this.btn_Temizle);
            this.panel3.Controls.Add(this.m_txtSearchName);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.m_txtSearchSurname);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.ForeColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1008, 129);
            this.panel3.TabIndex = 19;
            // 
            // m_checkDateFilter
            // 
            this.m_checkDateFilter.AutoSize = true;
            this.m_checkDateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_checkDateFilter.Location = new System.Drawing.Point(397, 14);
            this.m_checkDateFilter.Name = "m_checkDateFilter";
            this.m_checkDateFilter.Size = new System.Drawing.Size(176, 24);
            this.m_checkDateFilter.TabIndex = 43;
            this.m_checkDateFilter.Text = "Tarihe Göre Filtrele";
            this.m_checkDateFilter.UseVisualStyleBackColor = true;
            this.m_checkDateFilter.CheckedChanged += new System.EventHandler(this.m_checkDateFilter_CheckedChanged);
            // 
            // dtp_BeginTime
            // 
            this.dtp_BeginTime.Enabled = false;
            this.dtp_BeginTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_BeginTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BeginTime.Location = new System.Drawing.Point(397, 41);
            this.dtp_BeginTime.Name = "dtp_BeginTime";
            this.dtp_BeginTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_BeginTime.TabIndex = 39;
            // 
            // dtp_EndTime
            // 
            this.dtp_EndTime.Enabled = false;
            this.dtp_EndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndTime.Location = new System.Drawing.Point(512, 41);
            this.dtp_EndTime.Name = "dtp_EndTime";
            this.dtp_EndTime.Size = new System.Drawing.Size(109, 27);
            this.dtp_EndTime.TabIndex = 42;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(290, 45);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(93, 20);
            this.label13.TabIndex = 40;
            this.label13.Text = "Kayıt Tarihi";
            // 
            // btn_ExceldeAc
            // 
            this.btn_ExceldeAc.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ExceldeAc.ForeColor = System.Drawing.Color.Black;
            this.btn_ExceldeAc.Location = new System.Drawing.Point(415, 80);
            this.btn_ExceldeAc.Margin = new System.Windows.Forms.Padding(4);
            this.btn_ExceldeAc.Name = "btn_ExceldeAc";
            this.btn_ExceldeAc.Size = new System.Drawing.Size(147, 38);
            this.btn_ExceldeAc.TabIndex = 17;
            this.btn_ExceldeAc.Text = "Excele Çevir";
            this.btn_ExceldeAc.UseVisualStyleBackColor = true;
            this.btn_ExceldeAc.Click += new System.EventHandler(this.bttn_Excel_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.Controls.Add(this.label11);
            this.panel4.Controls.Add(this.bttn_Duzenle);
            this.panel4.Controls.Add(this.bttn_Sil);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.ForeColor = System.Drawing.Color.Black;
            this.panel4.Location = new System.Drawing.Point(0, 600);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1008, 63);
            this.panel4.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(0, 35);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(181, 28);
            this.label11.TabIndex = 18;
            this.label11.Text = "Hasta Kayıt Sayfası";
            // 
            // bttn_Duzenle
            // 
            this.bttn_Duzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttn_Duzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.bttn_Duzenle.Location = new System.Drawing.Point(742, 0);
            this.bttn_Duzenle.Margin = new System.Windows.Forms.Padding(4);
            this.bttn_Duzenle.Name = "bttn_Duzenle";
            this.bttn_Duzenle.Size = new System.Drawing.Size(133, 63);
            this.bttn_Duzenle.TabIndex = 17;
            this.bttn_Duzenle.TabStop = false;
            this.bttn_Duzenle.Text = "Düzenle";
            this.bttn_Duzenle.UseVisualStyleBackColor = true;
            this.bttn_Duzenle.Click += new System.EventHandler(this.bttn_Duzenle_Click);
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.dataGridView1);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.ForeColor = System.Drawing.Color.Black;
            this.panel5.Location = new System.Drawing.Point(0, 129);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1008, 471);
            this.panel5.TabIndex = 20;
            // 
            // frmPatien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1448, 663);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(76)))), ((int)(((byte)(89)))));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPatien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Kayıt";
            this.Load += new System.EventHandler(this.frmPatien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DateTimePicker m_dtBirthDay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox m_txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox m_txtPatienId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox m_txtAdres;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox m_comDistrict;
        private System.Windows.Forms.ComboBox m_comCity;
        private System.Windows.Forms.TextBox m_txtSearchName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox m_txtSearchSurname;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox m_txtPhone;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox m_txtSurname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Kaydet_bttn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button bttn_Sil;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button bttn_Duzenle;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckBox m_checkDateFilter;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button bttnExit;
    }
}