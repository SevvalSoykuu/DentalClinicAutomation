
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
using Clinical.Orchestration;
using Clinical.Types.Contracts;


namespace ClinicalProject.View.Patien
{
    public partial class frmPatientSelection : Form
    {
        public frmPatientSelection()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        public int SelectedPatienId { get; set; }
        private PatienOrchestration _patienOrch = new PatienOrchestration();

        private void GetFilterList()
        {
            if (dtp_BeginTime.Value > dtp_EndTime.Value)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            } 
            PatienRequest filter =new PatienRequest();
            filter.Surname = txt_SearchSurname.Text;
            filter.Name= txt_SearchName.Text;    
            filter.BeginDate = dtp_BeginTime.Value;
            filter.EndDate = dtp_EndTime.Value;
            filter.CheckDateFilter = check_DateFilter.Checked;
            List<PatienContract> list = _patienOrch.GetPatienList(filter);
            dataGridView1.DataSource = list;
            
            CreatingSelectionColumns();
            dataGridView1.Columns["colSelect"].HeaderText = "Seç";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSelect"]).Text = "Seç";
            GetColumns();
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
        private void frmPatientSelection_Load(object sender, EventArgs e)
        {
            GetFilterList();
            this.Text = "Hasta Seç";
            btn_Exit.Visible = false;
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
        private void Clean()
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = "";
            dtp_BeginTime.Value = DateTime.Now;
            dtp_EndTime.Value = DateTime.Now;
            check_DateFilter.Checked = false;
        }
        private void GetColumns()
        {
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.Columns["Name"].HeaderText = "İsim";
            dataGridView1.Columns["Surname"].HeaderText = "Soyisim";
            dataGridView1.Columns["BirthDay"].HeaderText = "Doğum Tarihi";
            dataGridView1.Columns["Phone"].HeaderText = "Telefon";
            dataGridView1.Columns["Adress"].HeaderText = "Adres";
            dataGridView1.Columns["CityName"].HeaderText = "Şehir";
            dataGridView1.Columns["DistrictName"].HeaderText = "İlçe";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }

        private void btn_List_Click_1(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void check_DateFilter_CheckedChanged_1(object sender, EventArgs e)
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
        private void btn_Clean_Click_1(object sender, EventArgs e)
        {
            Clean();
        }
        private void btn_AddPatien_Click(object sender, EventArgs e)
        {
            frmPatien frmPatien = new frmPatien();
            frmPatien.ShowDialog();
            GetFilterList();
        }
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int PatientId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["PatienId"].Value);
         
            string ColumnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (ColumnName != "colSelect") return;
            SelectedPatienId = PatientId;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
