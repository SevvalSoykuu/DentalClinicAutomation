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
    public partial class frmPatienFileList : Form
    {
        public bool SecimModu { get; set; } = false;
        public int SecilenId { get; private set; }   // get herkese açık → PatienFile2 bunu okuyabilir.//set private → sadece frmHastaDosyalari'nin kendi içinden değiştirilebilir, dışarıdan biri yanlışlıkla değiştiremez.
        public frmPatienFileList()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void HastalariGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select
  Pt.PatienId As 'id'
,Pt.Name + ' ' + Pt.Surname As'Hasta Adı'
,Pt.Phone As 'Telefon'
,Pt.Adress As 'Adres'
  From Patien As Pt 
  Where Pt.Status =@Status
AND (@name = '' OR Pt.Name Like @name)
AND (@Surname='' OR Pt.Surname Like @Surname)
AND (@DateFilterActive =0 OR Pt.InsertDateTime BETWEEN @StartTime AND @EndTime)
  Order By Pt.InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@name", "%" + txtSearchName.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@Surname", "%" + txtSearchSurname.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", checkDateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartTime", dtp_BeginTime.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@EndTime", dtp_EndTime.Value.Date);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void VerileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select
  Pt.PatienId As 'id'
  ,PF.PatienFileId As 'Dosya Numarası'
  ,Pt.Name + Pt.Surname As 'Hasta Adı'
  ,PF.InsertDateTime As 'Kayıt Tarihi'
  ,PF.UpdateDateTime As 'Güncelleme Tarihi' 
  From PatienFile As PF 
  LEFT JOIN Patien AS Pt ON PF.PatienId = Pt.PatienId 
  Where PF.Status =@Status
AND (@name = '' OR Pt.Name Like @name)
AND (@Surname='' OR Pt.Surname Like @Surname)
AND (@DateFilterActive =0 OR PF.InsertDateTime BETWEEN @StartTime AND @EndTime)
  Order By PF.InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@name", "%" + txtSearchName.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@Surname", "%" + txtSearchSurname.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", checkDateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartTime", dtp_BeginTime.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@EndTime", dtp_EndTime.Value.Date);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void bttn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kayıt seçin.");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            if (SecimModu)
            {
                SecilenId = id;
                HastalariGoster();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else 
            {
                frmPatienFile frm = new frmPatienFile();
                frm.PatienId = id;
                frm.ShowDialog();   
            }
        }
        private void frmPatienFileList_Load(object sender, EventArgs e)
        {
            if (SecimModu)
            {
                HastalariGoster();
                this.Text = "Hasta Seç";
                checkDeleted.Visible = false;
                bttnExit.Visible = true;
            }
            else if (!SecimModu)
            {
                VerileriGoster();
                bttnExit.Visible = false;
            }
        }
        private void m_checkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (checkDateFilter.Checked)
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
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            txtSearchSurname.Text = "";
            checkDateFilter.Checked = false;
            checkDeleted.Checked = false;
            VerileriGoster();
        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            VerileriGoster();
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                bttn_Duzenle_Click(sender, e);
        }
        private void checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (SecimModu)
            {
                HastalariGoster();
            }
            else
            {
                VerileriGoster();
            }
        }
        private void bttn_HastaEkle_Click(object sender, EventArgs e)
        {
            frmPatien frmPatien = new frmPatien();
            frmPatien.ShowDialog();
        }
    }
}
