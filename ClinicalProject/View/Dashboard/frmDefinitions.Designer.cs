namespace ClinicalProject.View.Dashboard
{
    partial class frmDefinitions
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.bttn_EmployeeTypes = new System.Windows.Forms.Button();
            this.btnEmployePaymentType = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnEmployePaymentType);
            this.panel1.Controls.Add(this.bttn_EmployeeTypes);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1096, 607);
            this.panel1.TabIndex = 0;
            // 
            // bttn_EmployeeTypes
            // 
            this.bttn_EmployeeTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bttn_EmployeeTypes.Location = new System.Drawing.Point(46, 44);
            this.bttn_EmployeeTypes.Name = "bttn_EmployeeTypes";
            this.bttn_EmployeeTypes.Size = new System.Drawing.Size(261, 39);
            this.bttn_EmployeeTypes.TabIndex = 0;
            this.bttn_EmployeeTypes.Text = "Çalışan Tiplerini Düzenle";
            this.bttn_EmployeeTypes.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.bttn_EmployeeTypes.UseVisualStyleBackColor = true;
            this.bttn_EmployeeTypes.Click += new System.EventHandler(this.bttn_EmployeeTypes_Click);
            // 
            // btnEmployePaymentType
            // 
            this.btnEmployePaymentType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmployePaymentType.Location = new System.Drawing.Point(46, 99);
            this.btnEmployePaymentType.Name = "btnEmployePaymentType";
            this.btnEmployePaymentType.Size = new System.Drawing.Size(261, 39);
            this.btnEmployePaymentType.TabIndex = 1;
            this.btnEmployePaymentType.Text = "Çalışan Ödeme Tiplerini Düzenle";
            this.btnEmployePaymentType.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEmployePaymentType.UseVisualStyleBackColor = true;
            this.btnEmployePaymentType.Click += new System.EventHandler(this.btnEmployePaymentType_Click);
            // 
            // frmDefinitions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 607);
            this.Controls.Add(this.panel1);
            this.Name = "frmDefinitions";
            this.Text = "Tanımlamalar";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button bttn_EmployeeTypes;
        private System.Windows.Forms.Button btnEmployePaymentType;
    }
}