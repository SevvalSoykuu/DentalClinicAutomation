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
    public partial class frmStockType : Form
    {
        public frmStockType()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void VerileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select  StockTypeId As 'id'
   ,TypeName AS 'Çeşit Adı'
   ,InsertDateTime As 'Kayıt Tarihi'
   ,UpdateDateTime As 'Güncelleme Tarihi'  
    from StockType
	WHERE Status = @Status
	Order By InsertDateTime ", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", m_checkDeleted.Checked ? 0 : 1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
            Connection.Close();
            GridButonlariniEkle();
            dataGridView1.Columns["colSil"].HeaderText = m_checkDeleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = m_checkDeleted.Checked ? "Geri Yükle" : "sil";

        }

        private void GridButonlariniEkle()
        {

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
            VerileriGoster();
            Temizle();
        }

        private void Kaydet()
        {
            throw new NotImplementedException();
        }

        private void Temizle()
        {
            throw new NotImplementedException();
        }
    }
}
