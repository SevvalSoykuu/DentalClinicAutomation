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
where Status = @Status
  from EmployeeTypes 
Order By InsertDateTime DESC
 ", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", m_checkDeleted.Checked ? 1:0);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["id"].Resizable = 0;

            Connection.Close();
            dataGridView1.Columns["colSil"].HeaderText=m_checkDeleted.Checked ? "Geri Yükle" : "Sil";  // Header text of the delete button changes based on the checkbox state
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = m_checkDeleted.Checked ? "Geri Yükle" : "sil";  // Button text of the delete button changes based on the checkbox state
        }
        private void frmEmployeeTypes_Load(object sender, EventArgs e)
        {
            GridButonlariniEkle();
            VerileriGoster();
        }

        private void GridButonlariniEkle()
        {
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
        }

        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            VerileriGoster();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string kolonAdi = dataGridView1.Columns[e.ColumnIndex].Name;

            if (kolonAdi == "colSil")
                SilVeyaGeriYukle();
            else if (kolonAdi == "colGuncelle")
                GuncelleyeHazirla();
        }

        private void SilVeyaGeriYukle()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            bool silinenlerGosteriliyor=m_checkDeleted.Checked;
            int yeniStatus = silinenlerGosteriliyor ? 0 : 1;// eğer silinenler gösteriliyorsa geri yükle, değilse sil
            
            string mesaj = silinenlerGosteriliyor ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if(Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE EmployeeTypes SET Status=@Status WHERE EmployeeTypeId=@Id", Connection);
            komut.Parameters.AddWithValue("@Status", yeniStatus);
            komut.Parameters.AddWithValue("@Id", SecilenId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void GuncelleyeHazirla()
        {
            if (dataGridView1.SelectedRows.Count == 0) return;
            txt_Id.Text= dataGridView1.SelectedRows[0].Cells["id"].Value.ToString();
            txt_Deger.Text= dataGridView1.SelectedRows[0].Cells["Çalışan Tipi"].Value.ToString();
        }
    }
}
