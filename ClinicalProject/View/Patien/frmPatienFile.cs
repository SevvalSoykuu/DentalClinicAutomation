using DocumentFormat.OpenXml.Office2010.Excel;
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
    public partial class frmPatienFile : Form
    {
        public frmPatienFile()
        {
            InitializeComponent();
        }
        public int SelectedPatienId;  //Hasta bul için 
        public int PatienId { get; set; }  // Listeden seçtiğimiz hasta
        public int PatienFileId { get; set; }  // listeden seçtiğimiz hastanın dosya idsi
       public int SelectedPatienAppointmentId { get; set; } // Randevu tablosundan gelen randevu idsi

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetPatienInfo(int secilenHastaId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd=new SqlCommand("sel_PatienById", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@PatienId", secilenHastaId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Adres.Text = satir["Adress"].ToString();
                txt_PatienName.Text = satir["Name"].ToString();
                txt_PatienSurname.Text = satir["Surname"].ToString();
                txt_PhoneNumber.Text = satir["Phone"].ToString();
            }
            Connection.Close();
        }
        private void frmPatienFile_Load(object sender, EventArgs e)
        {
            if (PatienFileId != 0 && PatienId != 0) // Burada hasta doyası da hasta da var ise
            {
                SelectedPatienId = PatienId;
                txt_PatienId.Text = PatienId.ToString();
                txt_PatienFileId.Text = PatienFileId.ToString();
                btn_PatienFileInsert.Enabled = false;
                btn_PatienSearch.Enabled = false;
                GetPatienInfo(PatienId);
            }
            else if (PatienFileId == 0 && PatienId != 0) // Burada Hasta dosyası yok ama hasta var ise
            {
                SelectedPatienId = PatienId;
                txt_PatienId.Text = PatienId.ToString();
                btn_PatienFileInsert.Enabled = true;
                btn_PatienSearch.Enabled = false;
                GetPatienInfo(PatienId);
            }

            this.KeyPreview = true;
            this.KeyDown += frmExitToKeyDown;
        }
        private void frmExitToKeyDown(object sender ,KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        public void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_PatienFile", Connection);  
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatienId", SelectedPatienId);
            int yeniId = Convert.ToInt32(cmd.ExecuteScalar());  // Yeni oluşturduğumuz dosya numarası burda alıyoruz ki randevu tablosuna da ekleyelim

            SqlCommand UpdateCmd=new SqlCommand("upt_AppointmentsForFile", Connection);
            UpdateCmd.CommandType = CommandType.StoredProcedure;
            UpdateCmd.Parameters.AddWithValue("@PatienFileId", yeniId);
            UpdateCmd.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
            UpdateCmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Hasta Dosyası Başarı ile oluşturuldu");
            txt_PatienFileId.Text = yeniId.ToString();
            PatienFileId = yeniId;
        }
        private void Clean()
        {
            txt_Adres.Text = "";
            txt_PatienFileId.Text = "";
            txt_PatienName.Text = "";
            txt_PatienSurname.Text = "";
            txt_PhoneNumber.Text = "";
            txt_PatienId.Text = "";
            SelectedPatienId = 0;
            PatienFileId = 0; 
            PatienId = 0; 
        }
        private void Delete()
        {
            var id = Convert.ToInt32(txt_PatienFileId.Text);
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_PatienFile", Connection);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatienFileId", id);
            cmd.ExecuteNonQuery();
            SqlCommand DeleteCmd = new SqlCommand("del_AppointmentsForFile", Connection);
            DeleteCmd.CommandType = CommandType.StoredProcedure;
            DeleteCmd.Parameters.AddWithValue("@PatienAppointmentId", SelectedPatienAppointmentId);
            DeleteCmd.ExecuteNonQuery();

            Connection.Close();
        }
        private void btn_PatienFileInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_PatienName.Text))
            {
                MessageBox.Show("Lütfen önce kayıtlı bir hasta seçiniz!"); return;
            }
            Insert();
            btn_PatienFileInsert.Enabled = false;
            btn_PatienSearch.Enabled = false;
           
            this.DialogResult = DialogResult.OK;
            //this.Close();
        }
        private void btn_PatienFileCancel_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show(
              "Bu Dosyayı iptal etmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
              "İptal Onayı",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning
          );
            if (secim == DialogResult.Yes)
            {
                try
                {
                    Delete();
                    btn_PatienFileInsert.Enabled = true;
                    btn_PatienSearch.Enabled = true;
                    Clean();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (Connection.State == ConnectionState.Open) Connection.Close();
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatientSelection frmPatientSelection = new frmPatientSelection();
            if (frmPatientSelection.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatientSelection.SelectedPatienId;
                txt_PatienId.Text = SelectedPatienId.ToString();
                GetPatienInfo(SelectedPatienId);
                btn_PatienFileInsert.Enabled = true; 
                btn_PatienFileCancel.Enabled = false;
                PatienId=SelectedPatienId;
            }
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
