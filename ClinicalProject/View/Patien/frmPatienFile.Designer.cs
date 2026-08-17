namespace ClinicalProject.View.Patien
{
    partial class frmPatienFile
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPationFileId = new System.Windows.Forms.TextBox();
            this.btn_PatienFileCancel = new System.Windows.Forms.Button();
            this.btn_PatienFileInsert = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_PatienSearch = new System.Windows.Forms.Button();
            this.m_txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.m_txtPatienName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.m_txtPatienSurname = new System.Windows.Forms.TextBox();
            this.txtPatienId = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.m_txtAdres = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 143);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(800, 207);
            this.panel3.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 350);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 100);
            this.panel2.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 143);
            this.panel1.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtPationFileId);
            this.groupBox2.Controls.Add(this.btn_PatienFileCancel);
            this.groupBox2.Controls.Add(this.btn_PatienFileInsert);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox2.Location = new System.Drawing.Point(503, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(141, 143);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dosya İşlemleri";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(7, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "Dosya Numarası";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtPationFileId
            // 
            this.txtPationFileId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPationFileId.Location = new System.Drawing.Point(6, 54);
            this.txtPationFileId.Name = "txtPationFileId";
            this.txtPationFileId.Size = new System.Drawing.Size(123, 27);
            this.txtPationFileId.TabIndex = 9;
            this.txtPationFileId.Text = "0";
            // 
            // btn_PatienFileCancel
            // 
            this.btn_PatienFileCancel.Location = new System.Drawing.Point(6, 114);
            this.btn_PatienFileCancel.Name = "btn_PatienFileCancel";
            this.btn_PatienFileCancel.Size = new System.Drawing.Size(123, 23);
            this.btn_PatienFileCancel.TabIndex = 8;
            this.btn_PatienFileCancel.Text = "Dosya İptal";
            this.btn_PatienFileCancel.UseVisualStyleBackColor = true;
            // 
            // btn_PatienFileInsert
            // 
            this.btn_PatienFileInsert.Location = new System.Drawing.Point(6, 85);
            this.btn_PatienFileInsert.Name = "btn_PatienFileInsert";
            this.btn_PatienFileInsert.Size = new System.Drawing.Size(123, 23);
            this.btn_PatienFileInsert.TabIndex = 7;
            this.btn_PatienFileInsert.Text = "Dosya Kayıt";
            this.btn_PatienFileInsert.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_txtAdres);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtPatienId);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btn_PatienSearch);
            this.groupBox1.Controls.Add(this.m_txtPhoneNumber);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.m_txtPatienName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.m_txtPatienSurname);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(503, 143);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hasta Bilgileri";
            // 
            // btn_PatienSearch
            // 
            this.btn_PatienSearch.Location = new System.Drawing.Point(85, 114);
            this.btn_PatienSearch.Name = "btn_PatienSearch";
            this.btn_PatienSearch.Size = new System.Drawing.Size(162, 23);
            this.btn_PatienSearch.TabIndex = 6;
            this.btn_PatienSearch.Text = "Hasta Bul";
            this.btn_PatienSearch.UseVisualStyleBackColor = true;
            // 
            // m_txtPhoneNumber
            // 
            this.m_txtPhoneNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtPhoneNumber.Location = new System.Drawing.Point(324, 15);
            this.m_txtPhoneNumber.Name = "m_txtPhoneNumber";
            this.m_txtPhoneNumber.Size = new System.Drawing.Size(162, 27);
            this.m_txtPhoneNumber.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(261, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Telefon";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // m_txtPatienName
            // 
            this.m_txtPatienName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtPatienName.Location = new System.Drawing.Point(85, 48);
            this.m_txtPatienName.Name = "m_txtPatienName";
            this.m_txtPatienName.Size = new System.Drawing.Size(162, 27);
            this.m_txtPatienName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(52, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Adı";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(26, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Soyadı";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // m_txtPatienSurname
            // 
            this.m_txtPatienSurname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtPatienSurname.Location = new System.Drawing.Point(85, 81);
            this.m_txtPatienSurname.Name = "m_txtPatienSurname";
            this.m_txtPatienSurname.Size = new System.Drawing.Size(162, 27);
            this.m_txtPatienSurname.TabIndex = 2;
            // 
            // txtPatienId
            // 
            this.txtPatienId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPatienId.Location = new System.Drawing.Point(85, 15);
            this.txtPatienId.Name = "txtPatienId";
            this.txtPatienId.Size = new System.Drawing.Size(162, 27);
            this.txtPatienId.TabIndex = 7;
            this.txtPatienId.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(9, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 18);
            this.label5.TabIndex = 8;
            this.label5.Text = "Hasta No";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // m_txtAdres
            // 
            this.m_txtAdres.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.m_txtAdres.ForeColor = System.Drawing.Color.Black;
            this.m_txtAdres.Location = new System.Drawing.Point(327, 49);
            this.m_txtAdres.Margin = new System.Windows.Forms.Padding(4);
            this.m_txtAdres.Multiline = true;
            this.m_txtAdres.Name = "m_txtAdres";
            this.m_txtAdres.Size = new System.Drawing.Size(159, 54);
            this.m_txtAdres.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(271, 53);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 21);
            this.label7.TabIndex = 16;
            this.label7.Text = "Adres";
            // 
            // frmPatienFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmPatienFile";
            this.Text = "PatienFile2";
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPationFileId;
        private System.Windows.Forms.Button btn_PatienFileCancel;
        private System.Windows.Forms.Button btn_PatienFileInsert;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_PatienSearch;
        private System.Windows.Forms.TextBox m_txtPhoneNumber;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox m_txtPatienName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox m_txtPatienSurname;
        private System.Windows.Forms.TextBox txtPatienId;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox m_txtAdres;
        private System.Windows.Forms.Label label7;
    }
}