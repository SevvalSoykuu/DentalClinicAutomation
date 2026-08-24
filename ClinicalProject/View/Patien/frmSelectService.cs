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
        private void GetList()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select Sr.ServiceId 
 ,St.TypeName As 'Hizmet Tipi'
 ,Sr.Description As 'Açıklama'
 ,Sr.Fee As 'Ücret'
 ,Sr.InsertDateTime As 'Kayıt Tarihi'
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
 from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.ServiceTypeId = St.ServiceTypeId
 Where Sr.Status =1
AND(@checkTypes=1 OR  St.ServiceTypeId = @ServiceTypeId)
 Order By St.TypeName", Connection);
            da.SelectCommand.Parameters.AddWithValue("@checkTypes", check_EmpTypes.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@ServiceTypeId", Convert.ToInt32(cmb_EmployeeTypes.SelectedValue));
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();

            dataGridView1.Columns["ServiceId"].Width = 2;
            dataGridView1.Columns["ServiceId"].MinimumWidth = 2;
            dataGridView1.Columns["ServiceId"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            CreatingSelectionColumns();
            dataGridView1.Columns["colSelect"].HeaderText = "Seç";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSelect"]).Text = "Seç";
        }
        private void frmSelectService_Load(object sender, EventArgs e)
        {
            GetList();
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
            GetList();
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
    }
}
