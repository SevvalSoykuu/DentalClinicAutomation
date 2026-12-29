using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinical.Types.Contracts;
using Clinical.Orchestration;

namespace ClinicalProject.View.Patien
{
    public partial class frmSelectService : Form
    {
        public frmSelectService()
        {
            InitializeComponent();
        }
        public int SelectedServiceId { get; set; }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        private void GetList( bool checkEmpTypes, int selectedTypeId)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();

            SqlCommand cmd = new SqlCommand("sel_ServicesByColumn", Connection);
            cmd.CommandType= CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@checkTypes", checkEmpTypes);
            cmd.Parameters.AddWithValue("@ServiceTypeId", selectedTypeId);
            cmd.Parameters.AddWithValue("@checkDeleted", 1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
            CreatingSelectionColumns();
            dataGridView1.Columns["colSelect"].HeaderText = "Seç";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSelect"]).Text = "Seç";
        }
        private void frmSelectService_Load(object sender, EventArgs e)
        {
            GetFilterList();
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
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void CreatingSelectionColumns()
        {
            if (dataGridView1.Columns.Contains("colSelect")) return;
            DataGridViewButtonColumn colSelect = new DataGridViewButtonColumn();
            colSelect.Name = "colSelect";
            colSelect.HeaderText = "Seç";
            colSelect.Text = "Seç";
            colSelect.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(colSelect);
            colSelect.DisplayIndex = 0;
        }
        private void check_EmpTypes_CheckedChanged(object sender, EventArgs e)
        {
            if (!check_EmpTypes.Checked) { cmb_EmployeeTypes.Visible = false; lbl_EmpTypes.Visible = false; }
            else { cmb_EmployeeTypes.Visible = true; lbl_EmpTypes.Visible = true; }
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetFilterList()
        {
            bool checkTypes = check_EmpTypes.Checked;
            int selectedTypeId = Convert.ToInt32(cmb_EmployeeTypes.SelectedValue);
            GetList( checkTypes, selectedTypeId);
        }
    }
}
