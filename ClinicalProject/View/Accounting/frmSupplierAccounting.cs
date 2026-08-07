using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View.Accounting
{
    public partial class frmSupplierAccounting : Form
    {
        public frmSupplierAccounting()
        {
            InitializeComponent();
        }
        public int SupplierId { get; set; }
        private void frmSupplierAccounting_Load(object sender, EventArgs e)
        {

        }
    }
}
