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

        private void btn_EmployeeTypesDesign_Click(object sender, EventArgs e)
        {
            frmEmployeeTypes frm = new frmEmployeeTypes();
            frm.ShowDialog();
        }

        private void btn_EmployePaymentTypeDesign_Click(object sender, EventArgs e)
        {
            frmEmployeePaymentTypes frm = new frmEmployeePaymentTypes();
            frm.ShowDialog();
        }

        private void btn_frmStockTypeDesign_Click(object sender, EventArgs e)
        {
            frmStockType frm = new frmStockType();
            frm.ShowDialog();
        }

        private void btn_frmExpenseTypeDesign_Click(object sender, EventArgs e)
        {
            frmExpenseCategory frm = new frmExpenseCategory();
            frm.ShowDialog();
        }

        private void btn_frmServiceListDesign_Click(object sender, EventArgs e)
        {
            frmServices frm = new frmServices();
            frm.ShowDialog();
        }

        private void btn_ServiceTypesDesign_Click(object sender, EventArgs e)
        {
            frmServiceTypes frm = new frmServiceTypes();
            frm.ShowDialog();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDefinitions_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }
        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }

        private void btn_CityDistrctTypesDesign_Click(object sender, EventArgs e)
        {
            frmCityDesign frm = new frmCityDesign();
            frm.ShowDialog();
        }
    }
}
