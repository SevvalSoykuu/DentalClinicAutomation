namespace ClinicalProject.View.Patien
{
    partial class frmServiceEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServiceEdit));
            this.txtServiceId = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_Kaydet = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.nupd_FeePrice = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_ServiceType = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblPatienName = new System.Windows.Forms.Label();
            this.chk_IsPaid = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtp_PaymentDate = new System.Windows.Forms.DateTimePicker();
            this.txtPatienId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtp_ServiceDate = new System.Windows.Forms.DateTimePicker();
            this.cmbDentist = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbAsistant = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_FeePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // txtServiceId
            // 
            this.txtServiceId.Enabled = false;
            this.txtServiceId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtServiceId.Location = new System.Drawing.Point(93, 12);
            this.txtServiceId.Name = "txtServiceId";
            this.txtServiceId.Size = new System.Drawing.Size(50, 27);
            this.txtServiceId.TabIndex = 68;
            this.txtServiceId.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Enabled = false;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(8, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 20);
            this.label8.TabIndex = 67;
            this.label8.Text = "Hizmet Id:";
            this.label8.Visible = false;
            // 
            // btn_Kaydet
            // 
            this.btn_Kaydet.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Kaydet.ForeColor = System.Drawing.Color.Black;
            this.btn_Kaydet.Location = new System.Drawing.Point(586, 354);
            this.btn_Kaydet.Name = "btn_Kaydet";
            this.btn_Kaydet.Size = new System.Drawing.Size(136, 40);
            this.btn_Kaydet.TabIndex = 66;
            this.btn_Kaydet.Text = "Kaydet";
            this.btn_Kaydet.UseVisualStyleBackColor = true;
            this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(524, 92);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 20);
            this.label6.TabIndex = 63;
            this.label6.Text = "Ücret";
            // 
            // nupd_FeePrice
            // 
            this.nupd_FeePrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nupd_FeePrice.Location = new System.Drawing.Point(586, 89);
            this.nupd_FeePrice.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nupd_FeePrice.Name = "nupd_FeePrice";
            this.nupd_FeePrice.Size = new System.Drawing.Size(136, 27);
            this.nupd_FeePrice.TabIndex = 62;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(53, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 20);
            this.label5.TabIndex = 60;
            this.label5.Text = "Açıklama";
            // 
            // txt_Description
            // 
            this.txt_Description.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_Description.Location = new System.Drawing.Point(145, 145);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new System.Drawing.Size(305, 201);
            this.txt_Description.TabIndex = 59;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(36, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 20);
            this.label2.TabIndex = 55;
            this.label2.Text = "Hizmet Türü";
            // 
            // cmb_ServiceType
            // 
            this.cmb_ServiceType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_ServiceType.FormattingEnabled = true;
            this.cmb_ServiceType.Location = new System.Drawing.Point(145, 94);
            this.cmb_ServiceType.Name = "cmb_ServiceType";
            this.cmb_ServiceType.Size = new System.Drawing.Size(305, 28);
            this.cmb_ServiceType.TabIndex = 54;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(284, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 25);
            this.label10.TabIndex = 71;
            this.label10.Text = "Hasta Adı ";
            // 
            // lblPatienName
            // 
            this.lblPatienName.AutoSize = true;
            this.lblPatienName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPatienName.Location = new System.Drawing.Point(424, 10);
            this.lblPatienName.Name = "lblPatienName";
            this.lblPatienName.Size = new System.Drawing.Size(69, 25);
            this.lblPatienName.TabIndex = 72;
            this.lblPatienName.Text = "label11";
            // 
            // chk_IsPaid
            // 
            this.chk_IsPaid.AutoSize = true;
            this.chk_IsPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chk_IsPaid.Location = new System.Drawing.Point(586, 119);
            this.chk_IsPaid.Name = "chk_IsPaid";
            this.chk_IsPaid.Size = new System.Drawing.Size(84, 24);
            this.chk_IsPaid.TabIndex = 76;
            this.chk_IsPaid.Text = "Ödendi";
            this.chk_IsPaid.UseVisualStyleBackColor = true;
            this.chk_IsPaid.CheckedChanged += new System.EventHandler(this.chk_IsPaid_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(470, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 20);
            this.label3.TabIndex = 75;
            this.label3.Text = "Ödeme Tarihi";
            // 
            // dtp_PaymentDate
            // 
            this.dtp_PaymentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_PaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_PaymentDate.Location = new System.Drawing.Point(586, 145);
            this.dtp_PaymentDate.Name = "dtp_PaymentDate";
            this.dtp_PaymentDate.Size = new System.Drawing.Size(136, 27);
            this.dtp_PaymentDate.TabIndex = 74;
            // 
            // txtPatienId
            // 
            this.txtPatienId.Enabled = false;
            this.txtPatienId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPatienId.Location = new System.Drawing.Point(93, 45);
            this.txtPatienId.Name = "txtPatienId";
            this.txtPatienId.Size = new System.Drawing.Size(50, 27);
            this.txtPatienId.TabIndex = 78;
            this.txtPatienId.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Enabled = false;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(8, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 77;
            this.label4.Text = "Hasta Id:";
            this.label4.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(470, 192);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 20);
            this.label7.TabIndex = 80;
            this.label7.Text = "Hizmet Tarihi";
            // 
            // dtp_ServiceDate
            // 
            this.dtp_ServiceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtp_ServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_ServiceDate.Location = new System.Drawing.Point(586, 189);
            this.dtp_ServiceDate.Name = "dtp_ServiceDate";
            this.dtp_ServiceDate.Size = new System.Drawing.Size(136, 27);
            this.dtp_ServiceDate.TabIndex = 79;
            // 
            // cmbDentist
            // 
            this.cmbDentist.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDentist.FormattingEnabled = true;
            this.cmbDentist.Location = new System.Drawing.Point(206, 362);
            this.cmbDentist.Name = "cmbDentist";
            this.cmbDentist.Size = new System.Drawing.Size(244, 28);
            this.cmbDentist.TabIndex = 81;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(8, 365);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 20);
            this.label1.TabIndex = 82;
            this.label1.Text = "İşlem Yapan Diş Hekimi";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(39, 399);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(157, 20);
            this.label9.TabIndex = 84;
            this.label9.Text = "Diş Hekimi Asistanı";
            // 
            // cmbAsistant
            // 
            this.cmbAsistant.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbAsistant.FormattingEnabled = true;
            this.cmbAsistant.Location = new System.Drawing.Point(206, 396);
            this.cmbAsistant.Name = "cmbAsistant";
            this.cmbAsistant.Size = new System.Drawing.Size(244, 28);
            this.cmbAsistant.TabIndex = 83;
            // 
            // frmServiceEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 431);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbAsistant);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbDentist);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtp_ServiceDate);
            this.Controls.Add(this.txtPatienId);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chk_IsPaid);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtp_PaymentDate);
            this.Controls.Add(this.lblPatienName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtServiceId);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btn_Kaydet);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nupd_FeePrice);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_Description);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmb_ServiceType);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmServiceEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmServiceEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupd_FeePrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtServiceId;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_Kaydet;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nupd_FeePrice;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_Description;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_ServiceType;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblPatienName;
        private System.Windows.Forms.CheckBox chk_IsPaid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtp_PaymentDate;
        private System.Windows.Forms.TextBox txtPatienId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtp_ServiceDate;
        private System.Windows.Forms.ComboBox cmbDentist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbAsistant;
    }
}