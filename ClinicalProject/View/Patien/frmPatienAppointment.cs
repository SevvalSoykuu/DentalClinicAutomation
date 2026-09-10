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
    public partial class frmPatienAppointment : Form
    {
        public frmPatienAppointment()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        public int SelectedPatienAppointmentId { get; set; }
        public int SelectedPatienIdUpdate { get; set; }
        private int SelectedPatienId { get; set; }
        private int SelectedPatienFileId { get; set; }
        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatientSelection frmPatientSelection = new frmPatientSelection();
            if (frmPatientSelection.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatientSelection.SelectedPatienId;
                txt_PatienId.Text = SelectedPatienId.ToString();
                GetPatienInfo(SelectedPatienId);
            }
        }
        private void GetPatienInfo(int selectedPatienId)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter("Select Name,Surname,Phone,Adress From Patien Where PatienId=@PatienId", Connection);
            da.SelectCommand.Parameters.AddWithValue("@PatienId", selectedPatienId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_PatienName.Text = satir["Name"].ToString();
                txt_PatienSurname.Text = satir["Surname"].ToString();
                txt_PhoneNumber.Text = satir["Phone"].ToString();
                txt_Adress.Text = satir["Adress"].ToString();
            }
            Connection.Close();
        }
        private void Insert()
        {
            if (SelectedPatienId == 0)
            {
                MessageBox.Show("Lütfen hasta seçiniz.");
                return;
            }

            if (cmb_Employee.SelectedValue == null)
            {
                MessageBox.Show("Lütfen personel seçiniz.");
                return;
            }

            TimeSpan StartTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentStartHour.Text) || !TimeSpan.TryParse(cmb_AppointmentStartHour.Text, out StartTime))
            {
                MessageBox.Show("Lütfen geçerli bir randevu saati seçiniz.");
                return;
            }

            TimeSpan EndTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentEndHour.Text) || !TimeSpan.TryParse(cmb_AppointmentEndHour.Text, out EndTime))
            {
                MessageBox.Show("Lütfen geçerli bir işlem süresi seçiniz.");
                return;
            }
            if (StartTime > EndTime)
            {
                MessageBox.Show("Randevu bitiş saati, başlangıç saatinden önce olamaz.");
                return;

            }
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("Insert Appointments(PatienId,EmployeeId,Description,AppointmentDate,StartTime,EndTime) values (@PatienId,@EmployeeId,@Description,@AppointmentDate,@StartTime,@EndTime)", Connection);
            komut.Parameters.AddWithValue("@PatienId", SelectedPatienId);
            komut.Parameters.AddWithValue("@EmployeeId", cmb_Employee.SelectedValue);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@AppointmentDate", dtp_AppointmentTime.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@StartTime", StartTime);
            komut.Parameters.AddWithValue("@EndTime", EndTime);
            //komut.Parameters.AddWithValue("@PatienFileId", SelectedPatienFileId);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Clean()
        {
            txt_Adress.Text = "";
            txt_Description.Text = "";
            txt_PatienAppointmentId.Text = "";
            txt_PatienId.Text = "";
            txt_PatienName.Text = "";
            txt_PatienSurname.Text = "";
            txt_PhoneNumber.Text = "";
            dtp_AppointmentTime.Value = DateTime.Now;
            cmb_Employee.SelectedIndex = -1;
            cmb_AppointmentEndHour.SelectedIndex = -1;
            cmb_AppointmentStartHour.SelectedIndex = -1;
            check_RequiresSurgery.Checked = false;
        }
        private void btn_PatienAppointmentInsert_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txt_PatienAppointmentId.Text))
            {
                Insert();
                Clean();
            }
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Appointments SET PatienId=@PatienId ,PatienFileId=@PatienFileId,EmployeeId=@EmployeeId, Description=@Description ,EndTime=@EndTime ,AppointmentDate=@AppointmentDate ,StartTime=@StartTime , UpdateDateTime=@UpdateDateTime WHERE PatienAppointmentId=@PatienAppointmentId", Connection);
            komut.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
            komut.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txt_PatienId.Text));
            komut.Parameters.AddWithValue("@EmployeeId", cmb_Employee.SelectedValue);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@AppointmentDate", dtp_AppointmentTime.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            if (SelectedPatienFileId == 0)
            {
                komut.Parameters.AddWithValue("@PatienFileId",DBNull.Value);
            }
            else
            {
                komut.Parameters.AddWithValue("@PatienFileId", SelectedPatienFileId);
            }

            TimeSpan StartTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentStartHour.Text) || !TimeSpan.TryParse(cmb_AppointmentStartHour.Text, out StartTime))
            {
                MessageBox.Show("Lütfen geçerli bir randevu saati seçiniz.");
                return;
            }
            TimeSpan EndTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentEndHour.Text) || !TimeSpan.TryParse(cmb_AppointmentEndHour.Text, out EndTime))
            {
                MessageBox.Show("Lütfen geçerli bir randevu bitiş saati seçiniz.");
                return;
            }
            if (StartTime > EndTime)
            {
                MessageBox.Show("Randevu bitiş saati, başlangıç saatinden önce olamaz.");
                return;
            }
            komut.Parameters.AddWithValue("@StartTime", StartTime);
            komut.Parameters.AddWithValue("@EndTime", EndTime);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Güncelleme işlemi başarıyla tamamlandı.","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        private void frmPatienAppointment_Load(object sender, EventArgs e)
        {
            GetEmployees();
            if (SelectedPatienAppointmentId != 0 && SelectedPatienIdUpdate != 0)
            {
                btn_Update.Enabled = true;
                btn_PatienAppointmentInsert.Enabled = false;
                txt_PatienAppointmentId.Text = SelectedPatienAppointmentId.ToString();
                txt_PatienId.Text = SelectedPatienIdUpdate.ToString();
                GetPatienInfo();
                GetAppointmentInfo(SelectedPatienAppointmentId);
            }
            else
            {
                btn_Update.Enabled = false;
                btn_PatienAppointmentCancel.Enabled = false;
            }
        }
    //Anlamadım bu metodu
        private void GetAppointmentInfo(int selectedPatienAppointmentId)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select StartTime,Description,EmployeeId,EndTime,AppointmentDate,PatienFileId From Appointments Where PatienAppointmentId=@PatienAppointmentId", Connection);
            da.SelectCommand.Parameters.AddWithValue("@PatienAppointmentId", selectedPatienAppointmentId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Description"] == DBNull.Value ? "" : satir["Description"].ToString();
  
                cmb_Employee.SelectedValue = satir["EmployeeId"].ToString();
                dtp_AppointmentTime.Value = Convert.ToDateTime(satir["AppointmentDate"]);
                TimeSpan dtStartValue;
                TimeSpan dtEndValue;
                if (satir["EndTime"] == DBNull.Value)
                {
                    dtEndValue = TimeSpan.Zero;
                }
                else
                {
                    dtEndValue = (TimeSpan)satir["EndTime"];
                }
                if (satir["StartTime"] == DBNull.Value)
                {
                    dtStartValue = TimeSpan.Zero;
                }
                else
                {
                    dtStartValue = (TimeSpan)satir["StartTime"];
                }

                string startStr = dtStartValue.ToString(@"hh\:mm");
                string endStr = dtEndValue.ToString(@"hh\:mm");

                cmb_AppointmentStartHour.SelectedItem = startStr;
                cmb_AppointmentEndHour.SelectedItem = endStr;

                SelectedPatienFileId = satir["PatienFileId"] == DBNull.Value ? 0 : Convert.ToInt32(satir["PatienFileId"]); 
            }
            Connection.Close();
        }

        private void GetPatienInfo()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"SELECT Name,Surname,Phone,Adress FROM Patien WHERE PatienId =@PatienId", Connection);
            da.SelectCommand.Parameters.AddWithValue("@PatienId", SelectedPatienIdUpdate);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_PhoneNumber.Text = satir["Phone"].ToString();
                txt_PatienSurname.Text = satir["Surname"].ToString();
                txt_PatienName.Text = satir["Name"].ToString();
                txt_Adress.Text = satir["Adress"].ToString();

            }
            Connection.Close();
        }

        private void GetEmployees()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select (Name +' '+  Surname) AS EmployeeName,EmployeeId from Employees WHERE EmployeeTypeId=1 AND Status=1 order by EmployeeId", Connection);
            da.Fill(dt);
            cmb_Employee.DataSource = null;
            cmb_Employee.DataSource = dt.Copy();
            cmb_Employee.DisplayMember = "EmployeeName";
            cmb_Employee.ValueMember = "EmployeeId";
            cmb_Employee.SelectedIndex = -1;
            Connection.Close();
        }

        private void btn_PatienAppointmentCancel_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show("Bu Randevuyu silmek istediğinize emin misiniz?", "İptal Onayı.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (secim == DialogResult.Yes)
            {
                try
                {
                    Delete();
                    Clean();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (Connection.State == ConnectionState.Open) Connection.Close();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void Delete()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Appointments SET Status = 0 WHERE PatienAppointmentId=@PatienAppointmentId ", Connection);
            komut.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }


        private int FindPatienFileId(int PatienId)
        {
            //burda hastanın dosyası var mı diye kontrol ediyorum 
            int result = 0;
            if(Connection.State==ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("SELECT PatienFileId FROM PatienFile WHERE PatienId = @PatienId AND Status = 1", Connection);
            komut.Parameters.AddWithValue("@PatienId",PatienId);
            object obj=komut.ExecuteScalar();  //ExecuteScalar() kullandık çünkü tek bir değer (tek kolon, tek satır) çekiyoruz
            if (obj != null)
            {
                result = Convert.ToInt32(obj);
            }
            Connection.Close();
            return result; ;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txt_PatienAppointmentId.Text))
            {
                btn_PatienAppointmentCancel.Enabled = true;
                Update();
                MessageBox.Show("Güncelleme işlemi başarıyla tamamlandı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Clean();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
