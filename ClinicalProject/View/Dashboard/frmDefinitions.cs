using ClinicalProject.View.Employee;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View.Dashboard
{
    public partial class frmDefinitions : Form
    {
        public frmDefinitions()
        {
            InitializeComponent();
        }

        private void bttn_EmployeeTypes_Click(object sender, EventArgs e)
        {
            frmEmployeeTypes frm = new frmEmployeeTypes();
            frm.ShowDialog();
        }

        private void btnEmployePaymentType_Click(object sender, EventArgs e)
        {
            frmEmployeePaymentTypes frm = new frmEmployeePaymentTypes();
            frm.ShowDialog();
        }
    }
}
