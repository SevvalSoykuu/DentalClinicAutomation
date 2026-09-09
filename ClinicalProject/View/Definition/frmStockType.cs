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

namespace ClinicalProject.View.Accounting
{
    public partial class frmStockType : Form
    {
        public frmStockType()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_StockTypeByColumn",Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;        
            Connection.Close();
        }
        private void GridButonlariniEkle()
        {
            if (dataGridView1.Columns.Contains("colUpdate")) return;
            DataGridViewButtonColumn colUpdate = new DataGridViewButtonColumn();
            colUpdate.Name = "colUpdate";
            colUpdate.HeaderText = "Güncelle";
            colUpdate.Text = "Güncelle";
            colUpdate.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
            colDelete.Name = "colDelete";
            colDelete.HeaderText = "Sil";
            colDelete.Text = "Sil";
            colDelete.UseColumnTextForButtonValue = true;

            dataGridView1.Columns.Add(colUpdate);
            dataGridView1.Columns.Add(colDelete);
            colUpdate.DisplayIndex = 0;
            colDelete.DisplayIndex = 1;
            colUpdate.Width = 50;
            colDelete.Width = 50;
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Lütfen bir değer giriniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Id.Text))
            {
                Insert();
            }
            else
            {
                Update();
            }
            Clean();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_StockType", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TypeName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@StockTypeId", txt_Id.Text);
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand cmd = new SqlCommand("insert_StockType", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TypeName", txt_Deger.Text);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Clean()
        {
            txt_Deger.Text = "";
            txt_Id.Text = "";
            check_Deleted.Checked = false;
            GetFilterList();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int id = dataGridView1.Rows[e.RowIndex].Cells["StockTypeId"].Value != null ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["StockTypeId"].Value) : 0;
            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (columnName == "colDelete")
                SilVeyaGeriYukle(id);
            else if (columnName == "colUpdate")
                GuncelleyeHazirla(id, e.RowIndex);
        }

        private void GuncelleyeHazirla(int id, int rowIndex)
        {
            txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["TypeName"].Value.ToString();
            txt_Id.Text = id.ToString();
        }

        private void SilVeyaGeriYukle(int id)
        {
            bool ShowDeleted = check_Deleted.Checked;
            int newStatus = ShowDeleted ? 1 : 0;
            string message= ShowDeleted ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(message, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_StockType", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", newStatus);
            cmd.Parameters.AddWithValue("@StockTypeId", id);
            cmd.ExecuteNonQuery();
            if (newStatus == 0)
            {
                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kayıt başarıyla geri yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
            Connection.Close();
        }
        private void frmStockType_Load(object sender, EventArgs e)
        {
            GetFilterList();
            dataGridView1.AllowUserToAddRows = false;
        }
        private void GetFilterList()
        {
            GetList(!check_Deleted.Checked);
            GridButonlariniEkle();
            dataGridView1.Columns["colDelete"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colDelete"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["StockTypeId"].Visible = false;
            dataGridView1.Columns["TypeName"].HeaderText = "Çalışan Tipi";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }
        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            GetFilterList();
        }
    }
}
