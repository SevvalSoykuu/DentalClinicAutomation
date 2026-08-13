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

namespace ClinicalProject.View.Employee
{
    public partial class frmEmployeeTypes : Form
    {
        public frmEmployeeTypes()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void VerileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select EmployeeTypeId As 'id' 
 ,TypeName As 'Çalışan Tipi'
 ,InsertDateTime As 'Kayıt Tarihi' 
 ,UpdateDateTime AS 'Güncelleme Tarihi'
  from EmployeeTypes 
where Status = @Status
Order By InsertDateTime DESC
 ", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", m_checkDeleted.Checked ? 0:1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;


            Connection.Close();
            GridButonlariniEkle();
            dataGridView1.Columns["colSil"].HeaderText=m_checkDeleted.Checked ? "Geri Yükle" : "Sil";  // Header text of the delete button changes based on the checkbox state
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = m_checkDeleted.Checked ? "Geri Yükle" : "sil";  // Button text of the delete button changes based on the checkbox state
          
        }
        private void frmEmployeeTypes_Load(object sender, EventArgs e)
        {
            VerileriGoster();
        }

        private void GridButonlariniEkle()
        {
            if (dataGridView1.Columns.Contains("colGuncelle")) return;

          DataGridViewButtonColumn colGuncelle = new DataGridViewButtonColumn();
            colGuncelle.Name = "colGuncelle";
            colGuncelle.HeaderText = "Güncelle";
            colGuncelle.Text = "Güncelle";
            colGuncelle.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn colSil=new DataGridViewButtonColumn();
            colSil.Name = "colSil";
            colSil.HeaderText = "Sil";
            colSil.Text = "Sil";
            colSil.UseColumnTextForButtonValue = true;

            dataGridView1.Columns.Add(colGuncelle);
            dataGridView1.Columns.Add(colSil);
            colGuncelle.DisplayIndex = 0;
            colSil.DisplayIndex = 1;
        }

        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            VerileriGoster();
        }

        

        private void SilVeyaGeriYukle(int id)
        {
            // if (dataGridView1.SelectedRows.Count == 0) return;
            //int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            bool silinenlerGosteriliyor=m_checkDeleted.Checked;
            int yeniStatus = silinenlerGosteriliyor ? 1 : 0;
            
            string mesaj = silinenlerGosteriliyor ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if(Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE EmployeeTypes SET Status=@Status WHERE EmployeeTypeId=@Id", Connection);
            komut.Parameters.AddWithValue("@Status", yeniStatus);
            komut.Parameters.AddWithValue("@Id", id);
            komut.ExecuteNonQuery();
            Connection.Close();
            VerileriGoster();
        }

        private void GuncelleyeHazirla(int rowindex ,int id)
        {
           // if (dataGridView1.SelectedRows.Count == 0) return;
            //txt_Id.Text= dataGridView1.SelectedRows[0].Cells["id"].Value.ToString();
            txt_Id.Text = Convert.ToString(id);
            txt_Deger.Text= dataGridView1.Rows[rowindex].Cells["Çalışan Tipi"].Value.ToString();
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Çalışan tipi boş olamaz.");
                return;
            }
            if(string.IsNullOrWhiteSpace(txt_Id.Text))
            {
                Kaydet();
            }
            else
            {
                Update();
            }
            VerileriGoster();
            Temizle();
        }

        private void Temizle()
        {
            txt_Id.Text = "";
            txt_Deger.Text = "";
        }

        private void Update()
        {
            if(Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Update EmployeeTypes Set TypeName=@TypeName, UpdateDateTime=@UpdateDateTime Where EmployeeTypeId=@Id", Connection);
            komut.Parameters.AddWithValue("@Id", txt_Id.Text);
            komut.Parameters.AddWithValue("@TypeName",txt_Deger.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);

            komut.ExecuteNonQuery();
            Connection.Close();
            
        }
        private void Kaydet()
        {
            if(Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert into EmployeeTypes(TypeName) Values (@TypeName)", Connection);
            komut.Parameters.AddWithValue("@TypeName",txt_Deger.Text);
            komut.ExecuteNonQuery();

            Connection.Close();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int id= dataGridView1.Rows[e.RowIndex].Cells["id"].Value != null ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value) : 0;

            string kolonAdi = dataGridView1.Columns[e.ColumnIndex].Name;

            if (kolonAdi == "colSil")
                SilVeyaGeriYukle(id);
            else if (kolonAdi == "colGuncelle")
                GuncelleyeHazirla(e.RowIndex,id); //buradak rowIndex, tıklanan satırın indexini temsil eder ve GuncelleyeHazirla metoduna iletilir.
        }
    }
}
