using ClinicalProject.View.Accounting;
using ClinicalProject.View.Definition;
using ClinicalProject.View.Employee;
using ClinicalProject.View.Patien;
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

        private void frmStockType_Click(object sender, EventArgs e)
        {
            frmStockType frm = new frmStockType();
            frm.ShowDialog();
        }

        private void frmExpenseType_Click(object sender, EventArgs e)
        {
            frmExpenseCategory frm = new frmExpenseCategory();
            frm.ShowDialog();
        }

        private void bttnServiceTypes_Click(object sender, EventArgs e)
        {
            frmServiceTypes frm = new frmServiceTypes();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmServices frm = new frmServices();
            frm.ShowDialog();
        }

        private void bttnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
