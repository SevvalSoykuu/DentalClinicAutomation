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
        public int PatienId { get; set; }  // Hasta Id
        public int PatienFileId { get; set; }  // Hasta Dosya Id

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");


        private void GetPatienInfo(int secilenHastaId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select Pt.Name 
  ,Pt.Surname
  ,Pt.Adress
  ,Pt.Phone
  from Patien As Pt
  Where Pt.PatienId = @PatienId", Connection);
            da.SelectCommand.Parameters.AddWithValue("@PatienId", secilenHastaId);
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
  //      public void VerileriGoster()
  //      {
  //          if (Connection.State == ConnectionState.Closed)
  //              Connection.Open();
  //          SqlDataAdapter da = new SqlDataAdapter(@"Select PF.PatienFileId As 'Dosya Numarası'
  //,Pt.Name + Pt.Surname As 'Hasta Adı'
  //,PF.InsertDateTime As 'Kayıt Tarihi'
  //,PF.UpdateDateTime As 'Güncelleme Tarihi' 
  //From PatienFile As PF 
  //LEFT JOIN Patien AS Pt ON PF.PatienId = Pt.PatienId 
  //Where  Pt.PatienId= @PatienId
  //AND PF.Status=1
  //Order By PF.InsertDateTime", Connection);
  //          da.SelectCommand.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txt_PatienId.Text));
  //          DataTable dt = new DataTable();
  //          da.Fill(dt);
  //          dataGridView1.DataSource = dt;
  //          Connection.Close();
  //      }
        private void frmPatienFile_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txt_PatienId.Text))
            {
               // VerileriGoster();
            }
            if (PatienFileId != 0 && PatienId !=0) {
                SelectedPatienId = PatienId;
                txt_PatienId.Text = PatienId.ToString();
                txt_PatienFileId.Text = PatienFileId.ToString();
                btn_PatienFileInsert.Enabled = false;
                btn_PatienSearch.Enabled = false;
                GetPatienInfo(PatienId);
              //  VerileriGoster();
            } 
        }
        public void SaveFile_()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert Into PatienFile (PatienId) Values (@PatienId)", Connection);
            komut.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txt_PatienId.Text));
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        public void SaveFile()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"
        Insert Into PatienFile (PatienId) 
        Values (@PatienId);
        SELECT CAST(SCOPE_IDENTITY() AS int);", Connection);

            komut.Parameters.AddWithValue("@PatienId", PatienId);

            int yeniId = Convert.ToInt32(komut.ExecuteScalar());

            Connection.Close();

            txt_PatienFileId.Text = yeniId.ToString();

            MessageBox.Show("Hasta Dosyası Başarı ile oluşturuldu");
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
            SqlCommand komut = new SqlCommand("Update PatienFile Set Status =0 Where PatienFileId =@PatienFileId", Connection);
            komut.Parameters.AddWithValue("@PatienFileId", id);
            komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void bttn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_PatienFileInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_PatienName.Text))
            {
                MessageBox.Show("Lütfen önce kayıtlı bir hasta seçiniz!"); return;
            }
            SaveFile();
            btn_PatienFileInsert.Enabled = false;
            btn_PatienSearch.Enabled = false;

            //  VerileriGoster();
        }

        private void btn_PatienFileCancel_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.SelectedRows.Count <= 0)
            //{
            //    MessageBox.Show("Lütfen silmek istediğiniz dosyayı seçiniz!");
            //    return;
            //}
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
               // VerileriGoster();
            }
        }

        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatienFileList frmPatienFileList = new frmPatienFileList();
            frmPatienFileList.SecimModu = true;
            if (frmPatienFileList.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatienFileList.SecilenId;
                txt_PatienId.Text = SelectedPatienId.ToString();
                GetPatienInfo(SelectedPatienId);
            }
          //  VerileriGoster();
        }
    }
}
