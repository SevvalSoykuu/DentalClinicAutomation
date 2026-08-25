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

namespace ClinicalProject.View.Accounting
{
    public partial class frmExpenseCategory : Form
    {
        public frmExpenseCategory()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");

        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select ExpenseCategoryId As 'id'
 ,CategoryName As 'Kategori Adı'
 ,InsertDateTime AS 'Kayıt Tarihi'
 ,UpdateDateTime AS 'Güncelleme Tarihi'
  from ExpenseCategory
  WHERE Status =@Status
  Order By InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;

            Connection.Close();
            GridKolonlarınıGetir();
            dataGridView1.Columns["colSil"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";  
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";  
        }
        private void GridKolonlarınıGetir()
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
        private void frmExpenseCategory_Load(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked);
        }
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
          Temizle();
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txt_Deger.Text)) 
            {
                MessageBox.Show("Kategori Adı boş olamaz.");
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
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Update ExpenseCategory Set CategoryName=@CategoryName, UpdateDateTime=@UpdateDateTime Where ExpenseCategoryId=@Id", Connection);
            komut.Parameters.AddWithValue("@CategoryName", txt_Deger.Text);
            komut.Parameters.AddWithValue("@Id", txt_Id.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Temizle()
        {
            txt_Deger.Text = "";
            txt_Id.Text = "";
        }
        private void Kaydet()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert into ExpenseCategory(CategoryName) Values (@CategoryName) ",Connection);
            komut.Parameters.AddWithValue("@CategoryName", txt_Deger.Text);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int id = dataGridView1.Rows[e.RowIndex].Cells["id"].Value != null? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value) : 0;
            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if(columnName == "colSil")
                SilVeyaGeriYukle(id);
            else if (columnName == "colGuncelle")
                GuncelleyeHazirla(e.RowIndex, id);
        }
        private void GuncelleyeHazirla(int rowIndex, int id)
        {
           txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["Kategori Adı"].Value.ToString();
            txt_Id.Text = Convert.ToString(id);
        }
        private void SilVeyaGeriYukle(int id)
        {
            bool SilinenlerGosteriliyor = check_Deleted.Checked;
            int yeniStatus = SilinenlerGosteriliyor ? 1 : 0;
            string mesaj = SilinenlerGosteriliyor ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE ExpenseCategory SET Status=@Status WHERE ExpenseCategoryId=@Id", Connection);
            komut.Parameters.AddWithValue("@Status", yeniStatus);
            komut.Parameters.AddWithValue("@Id", id);
            komut.ExecuteNonQuery();
            Connection.Close();
            GetList(check_Deleted.Checked);
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked);
        }
    }
}
