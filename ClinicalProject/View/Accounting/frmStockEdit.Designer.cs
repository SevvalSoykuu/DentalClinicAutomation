namespace ClinicalProject.View.Accounting
{
    partial class frmStockEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStockEdit));
            this.txt_StockName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_StockType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_Unit = new System.Windows.Forms.ComboBox();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nupd_Count = new System.Windows.Forms.NumericUpDown();
            this.nupd_PurchasePrise = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_ProductCode = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_Kaydet = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txtStockId = new System.Windows.Forms.TextBox();
            this.nupd_MinCount = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bttnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_Count)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_PurchasePrise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_MinCount)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_StockName
            // 
            this.txt_StockName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_StockName.Location = new System.Drawing.Point(152, 59);
            this.txt_StockName.Name = "txt_StockName";
            this.txt_StockName.Size = new System.Drawing.Size(204, 27);
            this.txt_StockName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(71, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Stok Adı";
            // 
            // cmb_StockType
            // 
            this.cmb_StockType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_StockType.FormattingEnabled = true;
            this.cmb_StockType.Location = new System.Drawing.Point(152, 112);
            this.cmb_StockType.Name = "cmb_StockType";
            this.cmb_StockType.Size = new System.Drawing.Size(204, 28);
            this.cmb_StockType.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(61, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Stok Türü";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(479, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Miktar";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(484, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Birim";
            // 
            // cmb_Unit
            // 
            this.cmb_Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmb_Unit.FormattingEnabled = true;
            this.cmb_Unit.Items.AddRange(new object[] {
            "Adet",
            "Kutu",
            "Paket",
            "Şişe",
            "Tüp",
            "ml",
            "Litre",
            "Gram",
            "Kilogram",
            "Rulo",
            "Çift",
            "Şırınga"});
            this.cmb_Unit.Location = new System.Drawing.Point(545, 141);
            this.cmb_Unit.Name = "cmb_Unit";
            this.cmb_Unit.Size = new System.Drawing.Size(111, 28);
            this.cmb_Unit.TabIndex = 7;
            // 
            // txt_Description
            // 
            this.txt_Description.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_Description.Location = new System.Drawing.Point(152, 163);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new System.Drawing.Size(204, 168);
            this.txt_Description.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(65, 166);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Açıklama";
            // 
            // nupd_Count
            // 
            this.nupd_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nupd_Count.Location = new System.Drawing.Point(545, 60);
            this.nupd_Count.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nupd_Count.Name = "nupd_Count";
            this.nupd_Count.Size = new System.Drawing.Size(111, 27);
            this.nupd_Count.TabIndex = 10;
            // 
            // nupd_PurchasePrise
            // 
            this.nupd_PurchasePrise.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nupd_PurchasePrise.Location = new System.Drawing.Point(545, 185);
            this.nupd_PurchasePrise.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.nupd_PurchasePrise.Name = "nupd_PurchasePrise";
            this.nupd_PurchasePrise.Size = new System.Drawing.Size(111, 27);
            this.nupd_PurchasePrise.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(451, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "Alış Fiyatı";
            // 
            // txt_ProductCode
            // 
            this.txt_ProductCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_ProductCode.Location = new System.Drawing.Point(545, 235);
            this.txt_ProductCode.Name = "txt_ProductCode";
            this.txt_ProductCode.Size = new System.Drawing.Size(148, 27);
            this.txt_ProductCode.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(447, 238);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 20);
            this.label7.TabIndex = 14;
            this.label7.Text = "Ürün Kodu";
            // 
            // btn_Kaydet
            // 
            this.btn_Kaydet.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Kaydet.ForeColor = System.Drawing.Color.Black;
            this.btn_Kaydet.Location = new System.Drawing.Point(545, 290);
            this.btn_Kaydet.Name = "btn_Kaydet";
            this.btn_Kaydet.Size = new System.Drawing.Size(148, 40);
            this.btn_Kaydet.TabIndex = 46;
            this.btn_Kaydet.Text = "Kaydet";
            this.btn_Kaydet.UseVisualStyleBackColor = true;
            this.btn_Kaydet.Click += new System.EventHandler(this.btn_Kaydet_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Enabled = false;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(12, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 20);
            this.label8.TabIndex = 47;
            this.label8.Text = "Stock Id:";
            this.label8.Visible = false;
            // 
            // txtStockId
            // 
            this.txtStockId.Enabled = false;
            this.txtStockId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtStockId.Location = new System.Drawing.Point(92, 2);
            this.txtStockId.Name = "txtStockId";
            this.txtStockId.Size = new System.Drawing.Size(50, 27);
            this.txtStockId.TabIndex = 49;
            this.txtStockId.Visible = false;
            // 
            // nupd_MinCount
            // 
            this.nupd_MinCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nupd_MinCount.Location = new System.Drawing.Point(545, 101);
            this.nupd_MinCount.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nupd_MinCount.Name = "nupd_MinCount";
            this.nupd_MinCount.Size = new System.Drawing.Size(111, 27);
            this.nupd_MinCount.TabIndex = 51;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(408, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(129, 20);
            this.label9.TabIndex = 50;
            this.label9.Text = "Min Stok Miktarı";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bttnExit);
            this.panel2.Controls.Add(this.txtStockId);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 31);
            this.panel2.TabIndex = 52;
            // 
            // bttnExit
            // 
            this.bttnExit.Dock = System.Windows.Forms.DockStyle.Right;
            this.bttnExit.Image = ((System.Drawing.Image)(resources.GetObject("bttnExit.Image")));
            this.bttnExit.Location = new System.Drawing.Point(748, 0);
            this.bttnExit.Name = "bttnExit";
            this.bttnExit.Size = new System.Drawing.Size(36, 31);
            this.bttnExit.TabIndex = 16;
            this.bttnExit.UseVisualStyleBackColor = true;
            // 
            // frmStockEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 431);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.nupd_MinCount);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btn_Kaydet);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_ProductCode);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nupd_PurchasePrise);
            this.Controls.Add(this.nupd_Count);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_Description);
            this.Controls.Add(this.cmb_Unit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmb_StockType);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_StockName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmStockEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Stok Kayıt";
            this.Load += new System.EventHandler(this.frmStockEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupd_Count)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_PurchasePrise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupd_MinCount)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_StockName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_StockType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Unit;
        private System.Windows.Forms.TextBox txt_Description;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nupd_Count;
        private System.Windows.Forms.NumericUpDown nupd_PurchasePrise;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_ProductCode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_Kaydet;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtStockId;
        private System.Windows.Forms.NumericUpDown nupd_MinCount;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button bttnExit;
    }
}