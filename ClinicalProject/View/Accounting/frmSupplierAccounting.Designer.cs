namespace ClinicalProject.View.Accounting
{
    partial class frmSupplierAccounting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupplierAccounting));
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel4 = new System.Windows.Forms.Panel();
            this.bttn_Duzenle = new System.Windows.Forms.Button();
            this.btn_Sil = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chck_Unpaid = new System.Windows.Forms.CheckBox();
            this.chck_Paid = new System.Windows.Forms.CheckBox();
            this.checkDateFilter = new System.Windows.Forms.CheckBox();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.dtp_EndTime = new System.Windows.Forms.DateTimePicker();
            this.btn_Temizle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.dtp_BeginTime = new System.Windows.Forms.DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.bttnExit = new System.Windows.Forms.Button();
            this.txtSupplierAccountingId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chk_IsPaid = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dtp_PaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.nupd_Tutar = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_ProductType = new System.Windows.Forms.ComboBox();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Kaydet = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_Tutar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1315, 663);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 129);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(875, 471);
            this.dataGridView1.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.Controls.Add(this.bttn_Duzenle);
            this.panel4.Controls.Add(this.btn_Sil);
            this.panel4.Controls.Add(this.label11);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 600);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(875, 63);
            this.panel4.TabIndex = 1;
            // 
            // bttn_Duzenle
            // 
            this.bttn_Duzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttn_Duzenle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.bttn_Duzenle.Location = new System.Drawing.Point(615, 0);
            this.bttn_Duzenle.Name = "bttn_Duzenle";
            this.bttn_Duzenle.Size = new System.Drawing.Size(130, 35);
            this.bttn_Duzenle.TabIndex = 36;
            this.bttn_Duzenle.Text = "Düzenle";
            this.bttn_Duzenle.UseVisualStyleBackColor = true;
            this.bttn_Duzenle.Click += new System.EventHandler(this.bttn_Duzenle_Click);
            // 
            // btn_Sil
            // 
            this.btn_Sil.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Sil.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Sil.ForeColor = System.Drawing.Color.Black;
            this.btn_Sil.Location = new System.Drawing.Point(745, 0);
            this.btn_Sil.Name = "btn_Sil";
            this.btn_Sil.Size = new System.Drawing.Size(130, 35);
            this.btn_Sil.TabIndex = 35;
            this.btn_Sil.Text = "Sil";
            this.btn_Sil.UseVisualStyleBackColor = true;
            this.btn_Sil.Click += new System.EventHandler(this.btn_Sil_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(0, 35);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(163, 28);
            this.label11.TabIndex = 33;
            this.label11.Text = "Firma Muhasebe";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.chck_Unpaid);
            this.panel3.Controls.Add(this.chck_Paid);
            this.panel3.Controls.Add(this.checkDateFilter);
            this.panel3.Controls.Add(this.btn_ExceldeAc);
            this.panel3.Controls.Add(this.dtp_EndTime);
            this.panel3.Controls.Add(this.btn_Temizle);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.btn_Listele);
            this.panel3.Controls.Add(this.dtp_BeginTime);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(875, 129);
            this.panel3.TabIndex = 1;
            // 
            // chck_Unpaid
            // 
            this.chck_Unpaid.AutoSize = true;
            this.chck_Unpaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chck_Unpaid.Location = new System.Drawing.Point(455, 70);
            this.chck_Unpaid.Name = "chck_Unpaid";
            this.chck_Unpaid.Size = new System.Drawing.Size(125, 24);
            this.chck_Unpaid.TabIndex = 75;
            this.chck_Unpaid.Text = "Ödenecekler";
            this.chck_Unpaid.UseVisualStyleBackColor = true;
            this.chck_Unpaid.CheckedChanged += new System.EventHandler(this.chck_Unpaid_CheckedChanged);
            // 
            // chck_Paid
            // 
            this.chck_Paid.AutoSize = true;
            this.chck_Paid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chck_Paid.Location = new System.Drawing.Point(455, 40);
            this.chck_Paid.Name = "chck_Paid";
            this.chck_Paid.Size = new System.Drawing.Size(108, 24);
            this.chck_Paid.TabIndex = 74;
            this.chck_Paid.Text = "Ödenenler";
            this.chck_Paid.UseVisualStyleBackColor = true;
            this.chck_Paid.CheckedChanged += new System.EventHandler(this.chck_Paid_CheckedChanged);
            // 
            // checkDateFilter
            // 
            this.checkDateFilter.AutoSize = true;
            this.checkDateFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.checkDateFilter.Location = new System.Drawing.Point(155, 9);
            this.checkDateFilter.Name = "checkDateFilter";
            this.checkDateFilter.Size = new System.Drawing.Size(176, 24);
            this.checkDateFilter.TabIndex = 65;
            this.checkDateFilter.Text = "Tarihe Göre Filtrele";
            this.checkDateFilter.UseVisualStyleBackColor = true;
            this.checkDateFilter.CheckedChanged += new System.EventHandler(this.m_checkDateFilter_CheckedChanged);
            // 
            // btn_ExceldeAc
            // 
            this.btn_ExceldeAc.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ExceldeAc.ForeColor = System.Drawing.Color.Black;
            this.btn_ExceldeAc.Location = new System.Drawing.Point(302, 72);
            this.btn_ExceldeAc.Name = "btn_ExceldeAc";
            this.btn_ExceldeAc.Size = new System.Drawing.Size(130, 40);
            this.btn_ExceldeAc.TabIndex = 64;
            this.btn_ExceldeAc.Text = "Excele Çevir";
            this.btn_ExceldeAc.UseVisualStyleBackColor = true;
            this.btn_ExceldeAc.Click += new System.EventHandler(this.btn_ExceldeAc_Click);
            // 
            // dtp_EndTime
            // 
            this.dtp_EndTime.Enabled = false;
            this.dtp_EndTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_EndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_EndTime.Location = new System.Drawing.Point(302, 39);
            this.dtp_EndTime.Name = "dtp_EndTime";
            this.dtp_EndTime.Size = new System.Drawing.Size(130, 27);
            this.dtp_EndTime.TabIndex = 63;
            // 
            // btn_Temizle
            // 
            this.btn_Temizle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Temizle.ForeColor = System.Drawing.Color.Black;
            this.btn_Temizle.Location = new System.Drawing.Point(155, 72);
            this.btn_Temizle.Name = "btn_Temizle";
            this.btn_Temizle.Size = new System.Drawing.Size(130, 40);
            this.btn_Temizle.TabIndex = 60;
            this.btn_Temizle.Text = "Temizle";
            this.btn_Temizle.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(42, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 62;
            this.label1.Text = "Kayıt Tarihi";
            // 
            // btn_Listele
            // 
            this.btn_Listele.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Listele.ForeColor = System.Drawing.Color.Black;
            this.btn_Listele.Location = new System.Drawing.Point(10, 72);
            this.btn_Listele.Name = "btn_Listele";
            this.btn_Listele.Size = new System.Drawing.Size(130, 40);
            this.btn_Listele.TabIndex = 59;
            this.btn_Listele.Text = "Listele";
            this.btn_Listele.UseVisualStyleBackColor = true;
            this.btn_Listele.Click += new System.EventHandler(this.btn_Listele_Click);
            // 
            // dtp_BeginTime
            // 
            this.dtp_BeginTime.Enabled = false;
            this.dtp_BeginTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_BeginTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_BeginTime.Location = new System.Drawing.Point(155, 39);
            this.dtp_BeginTime.Name = "dtp_BeginTime";
            this.dtp_BeginTime.Size = new System.Drawing.Size(130, 27);
            this.dtp_BeginTime.TabIndex = 61;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.chk_IsPaid);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.dtp_PaymentDate);
            this.panel2.Controls.Add(this.lblSupplierName);
            this.panel2.Controls.Add(this.nupd_Tutar);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.cmb_ProductType);
            this.panel2.Controls.Add(this.txt_Description);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.btn_Kaydet);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(875, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(440, 663);
            this.panel2.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.bttnExit);
            this.panel5.Controls.Add(this.txtSupplierAccountingId);
            this.panel5.Controls.Add(this.label2);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(440, 31);
            this.panel5.TabIndex = 88;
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
            // txtSupplierAccountingId
            // 
            this.txtSupplierAccountingId.Enabled = false;
            this.txtSupplierAccountingId.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSupplierAccountingId.Location = new System.Drawing.Point(34, 3);
            this.txtSupplierAccountingId.Margin = new System.Windows.Forms.Padding(5);
            this.txtSupplierAccountingId.Name = "txtSupplierAccountingId";
            this.txtSupplierAccountingId.Size = new System.Drawing.Size(60, 28);
            this.txtSupplierAccountingId.TabIndex = 87;
            this.txtSupplierAccountingId.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Enabled = false;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(1, 6);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 21);
            this.label2.TabIndex = 86;
            this.label2.Text = "no";
            // 
            // chk_IsPaid
            // 
            this.chk_IsPaid.AutoSize = true;
            this.chk_IsPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chk_IsPaid.Location = new System.Drawing.Point(284, 492);
            this.chk_IsPaid.Name = "chk_IsPaid";
            this.chk_IsPaid.Size = new System.Drawing.Size(84, 24);
            this.chk_IsPaid.TabIndex = 73;
            this.chk_IsPaid.Text = "Ödendi";
            this.chk_IsPaid.UseVisualStyleBackColor = true;
            this.chk_IsPaid.CheckedChanged += new System.EventHandler(this.chk_IsPaid_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(4, 493);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 20);
            this.label7.TabIndex = 71;
            this.label7.Text = "Ödeme Tarihi";
            // 
            // dtp_PaymentDate
            // 
            this.dtp_PaymentDate.Enabled = false;
            this.dtp_PaymentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_PaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_PaymentDate.Location = new System.Drawing.Point(120, 490);
            this.dtp_PaymentDate.Name = "dtp_PaymentDate";
            this.dtp_PaymentDate.Size = new System.Drawing.Size(158, 27);
            this.dtp_PaymentDate.TabIndex = 70;
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSupplierName.ForeColor = System.Drawing.Color.Black;
            this.lblSupplierName.Location = new System.Drawing.Point(2, 61);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(86, 22);
            this.lblSupplierName.TabIndex = 69;
            this.lblSupplierName.Text = "Firma Adı";
            // 
            // nupd_Tutar
            // 
            this.nupd_Tutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nupd_Tutar.Location = new System.Drawing.Point(120, 450);
            this.nupd_Tutar.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.nupd_Tutar.Name = "nupd_Tutar";
            this.nupd_Tutar.Size = new System.Drawing.Size(158, 30);
            this.nupd_Tutar.TabIndex = 64;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(66, 455);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 20);
            this.label5.TabIndex = 68;
            this.label5.Text = "Tutar";
            // 
            // cmb_ProductType
            // 
            this.cmb_ProductType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_ProductType.ForeColor = System.Drawing.Color.Black;
            this.cmb_ProductType.FormattingEnabled = true;
            this.cmb_ProductType.Location = new System.Drawing.Point(120, 414);
            this.cmb_ProductType.Name = "cmb_ProductType";
            this.cmb_ProductType.Size = new System.Drawing.Size(158, 30);
            this.cmb_ProductType.TabIndex = 63;
            // 
            // txt_Description
            // 
            this.txt_Description.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_Description.ForeColor = System.Drawing.Color.Black;
            this.txt_Description.Location = new System.Drawing.Point(0, 129);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new System.Drawing.Size(440, 281);
            this.txt_Description.TabIndex = 62;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(-1, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 22);
            this.label3.TabIndex = 66;
            this.label3.Text = "Açıklama";
            // 
            // btn_Kaydet
            // 
            this.btn_Kaydet.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Kaydet.ForeColor = System.Drawing.Color.Black;
            this.btn_Kaydet.Location = new System.Drawing.Point(120, 536);
            this.btn_Kaydet.Name = "btn_Kaydet";
            this.btn_Kaydet.Size = new System.Drawing.Size(158, 40);
            this.btn_Kaydet.TabIndex = 65;
            this.btn_Kaydet.Text = "Kaydet";
            this.btn_Kaydet.UseVisualStyleBackColor = true;
            this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(30, 421);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 20);
            this.label4.TabIndex = 67;
            this.label4.Text = "Ürün Türü";
            // 
            // frmSupplierAccounting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1315, 663);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSupplierAccounting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmSupplierAccounting_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_Tutar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox checkDateFilter;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.DateTimePicker dtp_EndTime;
        private System.Windows.Forms.Button btn_Temizle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.DateTimePicker dtp_BeginTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtp_PaymentDate;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.NumericUpDown nupd_Tutar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_ProductType;
        private System.Windows.Forms.TextBox txt_Description;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Kaydet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox chk_IsPaid;
        private System.Windows.Forms.Button bttn_Duzenle;
        private System.Windows.Forms.Button btn_Sil;
        private System.Windows.Forms.TextBox txtSupplierAccountingId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chck_Unpaid;
        private System.Windows.Forms.CheckBox chck_Paid;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button bttnExit;
    }
}