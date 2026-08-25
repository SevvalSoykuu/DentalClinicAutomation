using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class frmAppointmentsList : Form
    {
        public frmAppointmentsList()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetFilterList(string Name, string Surname, DateTime StartDate, DateTime EndDate,bool DateFilterActive,bool DeletedFilterActive)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select 
  AP.PatienAppointmentId 
  ,Pt.PatienId
  ,Pt.Name + ' ' + Pt.Surname As 'Hasta Adı'
  ,AP.Description As 'Açıklama'
  ,Ep.Name AS 'Doktor'
  ,AP.AppointmentDate AS 'Randevu Tarihi'
  ,AP.StartTime AS 'Randevu Saati'
  ,AP.DurationMinutes AS 'İşlem Süresi'
  ,AP.InsertDateTime AS 'Kayıt Tarihi'
  ,AP.UpdateDateTime AS 'Güncelleme Tarihi'
  from Appointments As AP 
  LEFT JOIN Patien AS Pt ON AP.PatienId=Pt.PatienId
  LEFT JOIN Employees AS Ep ON AP.EmployeeId=Ep.EmployeeId
  WHERE AP.Status = @Status
  AND (@DateFilterActive =0  OR AP.AppointmentDate  Between @StartDate and @EndDate)
  AND (@name like '' OR Pt.Name like @name)
  AND (@surname like '' OR Pt.Surname like @surname)
  ORDER BY AP.InsertDateTime ", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", DeletedFilterActive ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", DateFilterActive ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartDate", StartDate);
            da.SelectCommand.Parameters.AddWithValue("@EndDate", EndDate);
            da.SelectCommand.Parameters.AddWithValue("@name", Name);
            da.SelectCommand.Parameters.AddWithValue("@surname", Surname);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            Connection.Close();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            FilterList();
        }

        private void btn_EditPatienAppointment_Click(object sender, EventArgs e)
        {
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Clean_Click(object sender, EventArgs e)
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = ""; check_DateFilter.Checked = false;
            check_Deleted.Checked = false;

        }

        private void frmAppointmentsList_Load(object sender, EventArgs e)
        {
            DateTime StartTime = DateTime.Today;
            DateTime EndTime= DateTime.Today.AddDays(1).AddSeconds(-1);
            string name = txt_SearchName.Text;
            string surname = txt_SearchSurname.Text;
            GetFilterList(name, surname, StartTime, EndTime,true,false);
            
            this.KeyPreview = true;
            this.KeyDown += frmExitToKeyDown;
        }
        private void frmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void FilterList()
        {
            DateTime StartTime = dtp_BeginTime.Value;
            DateTime EndTime = dtp_EndTime.Value.AddDays(1).AddSeconds(-1);
            string name= txt_SearchName.Text;
            string surname= txt_SearchSurname.Text;
            GetFilterList(name, surname, StartTime, EndTime, check_DateFilter.Checked, check_Deleted.Checked);
        }

        private void check_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked)
            {
                dtp_BeginTime.Visible = true;
                dtp_EndTime.Visible = true;
            }
            else
            {
                dtp_BeginTime.Visible = false;
                dtp_EndTime.Visible = false;
            }
           
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count<=0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz randevuyu seçiniz!","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning); return;
            }
            var SecilenId = dataGridView1.SelectedRows[0].Cells["PatienAppointmentId"].Value;
            if(SecilenId==null || SecilenId == DBNull.Value)
            {
                MessageBox.Show("Geçerli bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id=Convert.ToInt32(SecilenId);
            if(id==0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz randevuyu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu kaydı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (secim == DialogResult.Yes)
            {
                Deleted(id);
                FilterList();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Deleted(int id)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand(@"UPDATE Appointments SET Status =0  Where PatienAppointmentId=@PatienAppointmentId", Connection);
            komut.Parameters.AddWithValue("@PatienAppointmentId",id);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Deleted.Checked)
            {
                btn_Delete.Visible = false;
            }
            else
                btn_Delete.Visible = true;
        }
    }
}
