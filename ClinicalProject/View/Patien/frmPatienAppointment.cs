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
                // Seçilen hastanın zaten var olan bir dosyası var mı diye kontrol ediyorum
                // Dosya varsa PatienFileId dolu döner, yoksa 0 döner.
             /*   int bulunanPatienFileId = FindPatienFileId(SelectedPatienId);*/ //bu metodda dosya aradık ve result sonucunu döndürdüm int ile eğer result =0 ise dosya yok değilse vardır demek 

                //frmPatienFile frmPatienFile = new frmPatienFile();
                //frmPatienFile.PatienId = SelectedPatienId;
                //frmPatienFile.PatienFileId = bulunanPatienFileId;
                //frmPatienFile.ShowDialog();
                // frmPatienFile kapanınca (yeni oluşturulmuş ya da zaten var olan) PatienFileId'yi geri okuyoruz,
                // randevu kaydında foreign key olarak kullanılacak.
                //SelectedPatienFileId = frmPatienFile.PatienFileId;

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

            TimeSpan IslemSaat;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentHour.Text) || !TimeSpan.TryParse(cmb_AppointmentHour.Text, out IslemSaat))
            {
                MessageBox.Show("Lütfen geçerli bir randevu saati seçiniz.");
                return;
            }

            int Sure;
            if (string.IsNullOrWhiteSpace(cmb_DurationMinutes.Text) || !int.TryParse(cmb_DurationMinutes.Text, out Sure))
            {
                MessageBox.Show("Lütfen geçerli bir işlem süresi seçiniz.");
                return;
            }
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("Insert Appointments(PatienId,EmployeeId,Description,AppointmentDate,StartTime,DurationMinutes) values (@PatienId,@EmployeeId,@Description,@AppointmentDate,@StartTime,@DurationMinutes)", Connection);
            komut.Parameters.AddWithValue("@PatienId", SelectedPatienId);
            komut.Parameters.AddWithValue("@EmployeeId", cmb_Employee.SelectedValue);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@AppointmentDate", dtp_AppointmentTime.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@StartTime", IslemSaat);
            komut.Parameters.AddWithValue("@DurationMinutes", Sure);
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
            cmb_DurationMinutes.SelectedIndex = -1;
            cmb_AppointmentHour.SelectedIndex = -1;
        }
        private void btn_PatienAppointmentInsert_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txt_PatienAppointmentId.Text))
            {
                btn_PatienAppointmentCancel.Enabled = true;
                Update();
                Clean();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                Insert();
                Clean();
            }
            
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Appointments SET PatienId=@PatienId ,PatienFileId=@PatienFileId,EmployeeId=@EmployeeId, Description=@Description ,DurationMinutes=@DurationMinutes ,AppointmentDate=@AppointmentDate ,StartTime=@StartTime , UpdateDateTime=@UpdateDateTime WHERE PatienAppointmentId=@PatienAppointmentId", Connection);
            komut.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
            komut.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txt_PatienId.Text));
            komut.Parameters.AddWithValue("@EmployeeId", cmb_Employee.SelectedValue);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@AppointmentDate", dtp_AppointmentTime.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.Parameters.AddWithValue("@PatienFileId", SelectedPatienFileId);
            TimeSpan IslemSaat;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentHour.Text) || !TimeSpan.TryParse(cmb_AppointmentHour.Text, out IslemSaat))
            {
                MessageBox.Show("Lütfen geçerli bir randevu saati seçiniz.");
                return;
            }
            int Sure;
            if (string.IsNullOrWhiteSpace(cmb_DurationMinutes.Text) || !int.TryParse(cmb_DurationMinutes.Text, out Sure))
            {
                MessageBox.Show("Lütfen geçerli bir işlem süresi seçiniz.");
                return;
            }
            komut.Parameters.AddWithValue("@StartTime", IslemSaat);
            komut.Parameters.AddWithValue("@DurationMinutes", Sure);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Güncelleme işlemi başarıyla tamamlandı.","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        private void frmPatienAppointment_Load(object sender, EventArgs e)
        {
            GetEmployees();
            if (SelectedPatienAppointmentId != 0 && SelectedPatienIdUpdate != 0)
            {
                txt_PatienAppointmentId.Text = SelectedPatienAppointmentId.ToString();
                txt_PatienId.Text = SelectedPatienIdUpdate.ToString();
                GetPatienInfo();
                GetAppointmentInfo(SelectedPatienAppointmentId);
            }
            else
            {
                btn_PatienAppointmentCancel.Enabled = false;
            }
        }

        private void GetAppointmentInfo(int selectedPatienAppointmentId)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select StartTime,Description,EmployeeId,DurationMinutes,AppointmentDate,PatienFileId From Appointments Where PatienAppointmentId=@PatienAppointmentId", Connection);
            da.SelectCommand.Parameters.AddWithValue("@PatienAppointmentId", selectedPatienAppointmentId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Description"] == DBNull.Value ? "" : satir["Description"].ToString();
                //cmb_AppointmentHour.ValueMember = satir["StartTime"].ToString();
                cmb_DurationMinutes.Text = satir["DurationMinutes"].ToString();
                cmb_Employee.SelectedValue = satir["EmployeeId"].ToString();
                dtp_AppointmentTime.Value = Convert.ToDateTime(satir["AppointmentDate"]);
                DateTime dtValue;

                if (satir["StartTime"] == DBNull.Value)
                {
                    dtValue = DateTime.MinValue;
                }
                else
                {
                    dtValue = (DateTime)satir["StartTime"];
                }

                TimeSpan startTime = dtValue.TimeOfDay;
                string saatStr = startTime.ToString(@"hh\:mm");
                cmb_AppointmentHour.SelectedItem = saatStr;
                SelectedPatienFileId = satir["PatienFileId"] == DBNull.Value ? 0 : Convert.ToInt32(satir["PatienFileId"]); // 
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


    }
}
