using DevExpress.Utils;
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
    public partial class frmPatientSelection : Form
    {
        public frmPatientSelection()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        public int SelectedPatiendId { get; set; }
        private void GetPatienInfo()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select
  PatienId 
,Name + ' ' + Surname As'Hasta Adı'
,Phone As 'Telefon'
,Adress As 'Adres'
  From Patien  
  Where Status =@Status
AND (@name = '' OR Name Like @name)
AND (@Surname='' OR Surname Like @Surname)
AND (@DateFilterActive =0 OR InsertDateTime BETWEEN @StartTime AND @EndTime)
  Order By InsertDateTime desc", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", check_Deleted.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@name", "%" + txt_SearchName.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@Surname", "%" + txt_SearchSurname.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", check_DateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartTime", dtp_BeginTime.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@EndTime", dtp_EndTime.Value.Date);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = dt;
            Connection.Close();
            CreatingSelectionColumns();
            dataGridView1.Columns["colSelect"].HeaderText = "Seç";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSelect"]).Text = "Seç";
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
        private void check_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked)
            {
                dtp_BeginTime.Visible = true;
                dtp_EndTime.Visible = true;
                label13.Visible = true;
            }
            else
            {
                dtp_BeginTime.Visible = false;
                dtp_EndTime.Visible = false;
                label13.Visible = false;
            }
        }
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmPatientSelection_Load(object sender, EventArgs e)
        {
            GetPatienInfo();
            this.Text = "Hasta Seç";
            btn_Exit.Visible = false;
            btn_ExceldeAc.Visible = false;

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
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <= 0 || e.ColumnIndex <= 0) return;
            int PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["PatienId"].Value) != null ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["PatienId"].Value) : 0;
        string ColumnName=dataGridView1.Columns[e.ColumnIndex].Name;
            SelectedPatiendId=PatientId;
            //MessageBox.Show(PatientId.ToString());
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetPatienInfo();
        }
        private void btn_AddPatien_Click(object sender, EventArgs e)
        {
            frmPatien frmPatien = new frmPatien();
            frmPatien.ShowDialog();
        }

        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }

        private void Clean()
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = "";
            dtp_BeginTime.Value = DateTime.Now;
            dtp_EndTime.Value = DateTime.Now;
            check_DateFilter.Checked = false;
            check_Deleted.Checked = false;
        }
    }
}
