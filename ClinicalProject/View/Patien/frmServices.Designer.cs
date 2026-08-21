namespace ClinicalProject.View.Patien
{
    partial class frmServices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServices));
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Update = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_Duzenle = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.check_EmpTypes = new System.Windows.Forms.CheckBox();
            this.lbl_EmpTypes = new System.Windows.Forms.Label();
            this.cmb_EmployeeTypes = new System.Windows.Forms.ComboBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.btn_AddService = new System.Windows.Forms.Button();
            this.btn_Listele = new System.Windows.Forms.Button();
            this.check_Deleted = new System.Windows.Forms.CheckBox();
            this.btn_ExceldeAc = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_Delete);
            this.panel2.Controls.Add(this.btn_Update);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.btn_Duzenle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 601);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1215, 78);
            this.panel2.TabIndex = 1;
            // 
            // btn_Delete
            // 
            this.btn_Delete.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Delete.Image = global::ClinicalProject.Properties.Resources.delete_30dp_000000_FILL0_wght400_GRAD0_opsz24;
            this.btn_Delete.Location = new System.Drawing.Point(947, 0);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(69, 50);
            this.btn_Delete.TabIndex = 53;
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Update
            // 
            this.btn_Update.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Update.Image = ((System.Drawing.Image)(resources.GetObject("btn_Update.Image")));
            this.btn_Update.Location = new System.Drawing.Point(1016, 0);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(69, 50);
            this.btn_Update.TabIndex = 52;
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(0, 50);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(206, 28);
            this.label11.TabIndex = 51;
            this.label11.Text = "Hizmet Listesi Ekranı ";
            // 
            // btn_Duzenle
            // 
            this.btn_Duzenle.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Duzenle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Duzenle.ForeColor = System.Drawing.Color.Black;
            this.btn_Duzenle.Location = new System.Drawing.Point(1085, 0);
            this.btn_Duzenle.Name = "btn_Duzenle";
            this.btn_Duzenle.Size = new System.Drawing.Size(130, 78);
            this.btn_Duzenle.TabIndex = 49;
            this.btn_Duzenle.Text = "Düzenle";
            this.btn_Duzenle.UseVisualStyleBackColor = true;
            this.btn_Duzenle.Click += new System.EventHandler(this.btn_Duzenle_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.check_EmpTypes);
            this.panel3.Controls.Add(this.lbl_EmpTypes);
            this.panel3.Controls.Add(this.cmb_EmployeeTypes);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.btn_AddService);
            this.panel3.Controls.Add(this.btn_Listele);
            this.panel3.Controls.Add(this.check_Deleted);
            this.panel3.Controls.Add(this.btn_ExceldeAc);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1215, 89);
            this.panel3.TabIndex = 2;
            // 
            // check_EmpTypes
            // 
            this.check_EmpTypes.AutoSize = true;
            this.check_EmpTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_EmpTypes.Location = new System.Drawing.Point(688, 34);
            this.check_EmpTypes.Name = "check_EmpTypes";
            this.check_EmpTypes.Size = new System.Drawing.Size(220, 22);
            this.check_EmpTypes.TabIndex = 60;
            this.check_EmpTypes.Text = "Hizmet Tiplerine Göre Listele";
            this.check_EmpTypes.UseVisualStyleBackColor = true;
            this.check_EmpTypes.CheckedChanged += new System.EventHandler(this.check_EmpTypes_CheckedChanged);
            // 
            // lbl_EmpTypes
            // 
            this.lbl_EmpTypes.AutoSize = true;
            this.lbl_EmpTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_EmpTypes.Location = new System.Drawing.Point(576, 59);
            this.lbl_EmpTypes.Name = "lbl_EmpTypes";
            this.lbl_EmpTypes.Size = new System.Drawing.Size(98, 18);
            this.lbl_EmpTypes.TabIndex = 59;
            this.lbl_EmpTypes.Text = "Hizmet Tipleri";
            this.lbl_EmpTypes.Visible = false;
            // 
            // cmb_EmployeeTypes
            // 
            this.cmb_EmployeeTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_EmployeeTypes.FormattingEnabled = true;
            this.cmb_EmployeeTypes.Location = new System.Drawing.Point(688, 57);
            this.cmb_EmployeeTypes.Name = "cmb_EmployeeTypes";
            this.cmb_EmployeeTypes.Size = new System.Drawing.Size(220, 26);
            this.cmb_EmployeeTypes.TabIndex = 58;
            this.cmb_EmployeeTypes.Visible = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_Exit);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1215, 29);
            this.panel4.TabIndex = 57;
            // 
            // btn_Exit
            // 
            this.btn_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.Location = new System.Drawing.Point(1179, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(36, 29);
            this.btn_Exit.TabIndex = 16;
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // btn_AddService
            // 
            this.btn_AddService.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_AddService.ForeColor = System.Drawing.Color.Black;
            this.btn_AddService.Location = new System.Drawing.Point(431, 43);
            this.btn_AddService.Name = "btn_AddService";
            this.btn_AddService.Size = new System.Drawing.Size(130, 40);
            this.btn_AddService.TabIndex = 56;
            this.btn_AddService.Text = "Hizmet Ekle";
            this.btn_AddService.UseVisualStyleBackColor = true;
            this.btn_AddService.Click += new System.EventHandler(this.btn_AddService_Click);
            // 
            // btn_Listele
            // 
            this.btn_Listele.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Listele.ForeColor = System.Drawing.Color.Black;
            this.btn_Listele.Location = new System.Drawing.Point(160, 43);
            this.btn_Listele.Name = "btn_Listele";
            this.btn_Listele.Size = new System.Drawing.Size(130, 40);
            this.btn_Listele.TabIndex = 55;
            this.btn_Listele.Text = "Listele";
            this.btn_Listele.UseVisualStyleBackColor = true;
            this.btn_Listele.Click += new System.EventHandler(this.btn_Listele_Click);
            // 
            // check_Deleted
            // 
            this.check_Deleted.AutoSize = true;
            this.check_Deleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_Deleted.Location = new System.Drawing.Point(40, 45);
            this.check_Deleted.Name = "check_Deleted";
            this.check_Deleted.Size = new System.Drawing.Size(89, 22);
            this.check_Deleted.TabIndex = 51;
            this.check_Deleted.Text = "Silinenler";
            this.check_Deleted.UseVisualStyleBackColor = true;
            this.check_Deleted.CheckedChanged += new System.EventHandler(this.check_Deleted_CheckedChanged);
            // 
            // btn_ExceldeAc
            // 
            this.btn_ExceldeAc.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ExceldeAc.ForeColor = System.Drawing.Color.Black;
            this.btn_ExceldeAc.Location = new System.Drawing.Point(295, 43);
            this.btn_ExceldeAc.Name = "btn_ExceldeAc";
            this.btn_ExceldeAc.Size = new System.Drawing.Size(130, 40);
            this.btn_ExceldeAc.TabIndex = 50;
            this.btn_ExceldeAc.Text = "Excele Çevir";
            this.btn_ExceldeAc.UseVisualStyleBackColor = true;
            this.btn_ExceldeAc.Click += new System.EventHandler(this.btn_ExceldeAc_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 89);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1215, 512);
            this.dataGridView1.TabIndex = 3;
            // 
            // frmServices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 679);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmServices";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hizmetler Sayfası";
            this.Load += new System.EventHandler(this.frmServices_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btn_Listele;
        private System.Windows.Forms.CheckBox check_Deleted;
        private System.Windows.Forms.Button btn_ExceldeAc;
        private System.Windows.Forms.Button btn_Duzenle;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_AddService;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.Label lbl_EmpTypes;
        private System.Windows.Forms.ComboBox cmb_EmployeeTypes;
        private System.Windows.Forms.CheckBox check_EmpTypes;
    }
}