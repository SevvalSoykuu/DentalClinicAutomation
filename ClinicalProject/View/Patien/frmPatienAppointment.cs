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

        private int SelectedPatienId { get; set; }
        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatientSelection frmPatientSelection = new frmPatientSelection();
            if (frmPatientSelection.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatientSelection.SelectedPatiendId;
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
            komut.Parameters.AddWithValue("@Description",txt_Description.Text);
            komut.Parameters.AddWithValue("@AppointmentDate",dtp_AppointmentTime.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@StartTime",IslemSaat);
            komut.Parameters.AddWithValue("@DurationMinutes",Sure);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Clean()
        {
            txt_Adress.Text = "";
            txt_Description.Text = "";
            //txt_PatienAppointmentId = "";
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
            Insert();
            Clean();
        }
        private void frmPatienAppointment_Load(object sender, EventArgs e)
        {
            GetEmployees();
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
    }
}
