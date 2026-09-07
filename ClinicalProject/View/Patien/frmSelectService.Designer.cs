namespace ClinicalProject.View.Patien
{
    partial class frmSelectService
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelectService));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.check_EmpTypes = new System.Windows.Forms.CheckBox();
            this.lbl_EmpTypes = new System.Windows.Forms.Label();
            this.cmb_EmployeeTypes = new System.Windows.Forms.ComboBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.btn_List = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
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
            this.dataGridView1.Size = new System.Drawing.Size(916, 352);
            this.dataGridView1.TabIndex = 6;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label11);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 441);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(916, 78);
            this.panel2.TabIndex = 4;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(0, 55);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(176, 23);
            this.label11.TabIndex = 51;
            this.label11.Text = "Hizmet Seçimi Ekranı ";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.check_EmpTypes);
            this.panel3.Controls.Add(this.lbl_EmpTypes);
            this.panel3.Controls.Add(this.cmb_EmployeeTypes);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.btn_List);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(916, 89);
            this.panel3.TabIndex = 5;
            // 
            // check_EmpTypes
            // 
            this.check_EmpTypes.AutoSize = true;
            this.check_EmpTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.check_EmpTypes.Location = new System.Drawing.Point(277, 34);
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
            this.lbl_EmpTypes.Location = new System.Drawing.Point(165, 59);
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
            this.cmb_EmployeeTypes.Location = new System.Drawing.Point(277, 57);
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
            this.panel4.Size = new System.Drawing.Size(916, 29);
            this.panel4.TabIndex = 57;
            // 
            // btn_Exit
            // 
            this.btn_Exit.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_Exit.Image = ((System.Drawing.Image)(resources.GetObject("btn_Exit.Image")));
            this.btn_Exit.Location = new System.Drawing.Point(880, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(36, 29);
            this.btn_Exit.TabIndex = 16;
            this.btn_Exit.UseVisualStyleBackColor = true;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            // 
            // btn_List
            // 
            this.btn_List.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_List.ForeColor = System.Drawing.Color.Black;
            this.btn_List.Location = new System.Drawing.Point(19, 37);
            this.btn_List.Name = "btn_List";
            this.btn_List.Size = new System.Drawing.Size(130, 40);
            this.btn_List.TabIndex = 55;
            this.btn_List.Text = "Listele";
            this.btn_List.UseVisualStyleBackColor = true;
            this.btn_List.Click += new System.EventHandler(this.btn_List_Click);
            // 
            // frmSelectService
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 519);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSelectService";
            this.Text = "Hizmet Seç";
            this.Load += new System.EventHandler(this.frmSelectService_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.CheckBox check_EmpTypes;
        private System.Windows.Forms.Label lbl_EmpTypes;
        private System.Windows.Forms.ComboBox cmb_EmployeeTypes;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Button btn_List;
    }
}