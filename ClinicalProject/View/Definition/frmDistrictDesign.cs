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

namespace ClinicalProject.View.Definition
{
    public partial class frmDistrictDesign : Form
    {
        public frmDistrictDesign()
        {
            InitializeComponent();
        }
        public int CityId { get; set; }
        public string CityName { get; set; }
        private void frmDistrictDesign_Load(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked);
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select DistrictId 
	 ,DistrictName As 'İlçe Adı'
	 ,InsertDateTime As 'Kayıt Tarihi'
	 ,UpdateDateTime As 'Güncelleme Tarihi'
	 from Districts
	 where Status = @Status
     AND CityId = @CityId
	 ORDER BY DistrictId", Connection);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted);
            da.SelectCommand.Parameters.AddWithValue("@CityId",CityId);
            da.Fill(dt);

            Connection.Close();
            dataGridView1.Columns["DistrictId"].Width = 2;
            dataGridView1.Columns["DistrictId"].MinimumWidth = 2;   
            dataGridView1.Columns["DistrictId"].AutoSizeMode= DataGridViewAutoSizeColumnMode.NotSet;
            GridButonlariniEkle();
            dataGridView1.Columns["colSil"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";
        }
        private void GridButonlariniEkle()
        {
            if (dataGridView1.Columns.Contains("colGuncelle")) return;

            DataGridViewButtonColumn colGuncelle = new DataGridViewButtonColumn();
            colGuncelle.Name = "colGuncelle";
            colGuncelle.HeaderText = "Güncelle";
            colGuncelle.Text = "Güncelle";
            colGuncelle.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn colSil = new DataGridViewButtonColumn();
            colSil.Name = "colSil";
            colSil.HeaderText = "Sil";
            colSil.Text = "Sil";
            colSil.UseColumnTextForButtonValue = true;

            dataGridView1.Columns.Add(colGuncelle);
            dataGridView1.Columns.Add(colSil);
            colGuncelle.DisplayIndex = 0;
            colSil.DisplayIndex = 1;
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Update Districts Set DistrictName=@DistrictName, UpdateDateTime=@UpdateDateTime Where DistrictId=@DistrictId", Connection);
            komut.Parameters.AddWithValue("@DistrictName", txt_Deger.Text);
            komut.Parameters.AddWithValue("@DistrictId", txt_Id.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Kaydet()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert into Districts (DistrictName) Values (@DistrictName)", Connection);
            komut.Parameters.AddWithValue("@DistrictName", txt_Deger.Text);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int id = dataGridView1.Rows[e.RowIndex].Cells["DistrictId"].Value != null ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["DistrictId"].Value) : 0;
            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (columnName == "colSil")
                SilVeyaGeriYukle(id);
            else if (columnName == "colGuncelle")
                GuncellemeyeHazirla(id, e.RowIndex);
        }
        private void GuncellemeyeHazirla(int id, int rowIndex)
        {
            txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["Şehir Adı"].Value.ToString();
            txt_Id.Text=id.ToString();
        }
        private void SilVeyaGeriYukle(int id)
        {
            bool showDeleted = check_Deleted.Checked;
            int YeniStatus= showDeleted ? 1 : 0;
            string mesaj = showDeleted ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"UPDATE Districts Set Status = @Status Where DistrictId=@DistrictId", Connection);
            komut.Parameters.AddWithValue("@Status", YeniStatus);
            komut.Parameters.AddWithValue("@DistrictId",id);
            komut.ExecuteNonQuery();
            Connection.Close();

        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Lütfen bir değer giriniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Id.Text))
            {
                Kaydet();
            }
            else
            {
                Update();
            }
            GetList(check_Deleted.Checked);
            Temizle();
        }
        private void Temizle()
        {
            txt_Id.Text = "";
            txt_Deger.Text = "";
        }
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked); 
        }
    }
}
