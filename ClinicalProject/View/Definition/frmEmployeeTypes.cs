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

namespace ClinicalProject.View.Employee
{
    public partial class frmEmployeeTypes : Form
    {
        public frmEmployeeTypes()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_EmployeeTypesByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", checkDeleted);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void frmEmployeeTypes_Load(object sender, EventArgs e)
        {
            GetFilterList();
            dataGridView1.AllowUserToAddRows = false;
        }
        private void GetFilterList()
        {
            GetList(!check_Deleted.Checked);
            GridButonlariniEkle();
            dataGridView1.Columns["colDelete"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";  // Header text of the delete button changes based on the checkbox state
            ((DataGridViewButtonColumn)dataGridView1.Columns["colDelete"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";  // Button text of the delete button changes based on the checkbox state
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["EmployeeTypeId"].Visible = false;
            dataGridView1.Columns["TypeName"].HeaderText = "Çalışan Tipi";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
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
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void SilVeyaGeriYukle(int id)
        {
            bool ShowDeleted = check_Deleted.Checked;
            int newStatus = ShowDeleted ? 1 : 0;

            string mesaj = ShowDeleted ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_EmployeeTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", newStatus);
            cmd.Parameters.AddWithValue("@EmployeeTypeId", id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            if (newStatus == 0)
            {
                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kayıt başarıyla geri yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
        }
        private void GuncelleyeHazirla(int rowindex, int id)
        {
            txt_Id.Text = Convert.ToString(id);
            txt_Deger.Text = dataGridView1.Rows[rowindex].Cells["TypeName"].Value.ToString();
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Çalışan tipi boş olamaz.");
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
            SqlCommand cmd = new SqlCommand("upt_EmployeeTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeTypeId", txt_Id.Text);
            cmd.Parameters.AddWithValue("@TypeName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_EmployeeTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TypeName", txt_Deger.Text);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dataGridView1.Rows[e.RowIndex].IsNewRow) return;

            var id = dataGridView1.Rows[e.RowIndex].Cells["EmployeeTypeId"].Value;
               if (id == null && id == DBNull.Value)
            {
                MessageBox.Show("Bu satırda geçerli bir kayıt bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string kolonAdi = dataGridView1.Columns[e.ColumnIndex].Name;
            int idValue = Convert.ToInt32(id);
            if (kolonAdi == "colDelete")
                SilVeyaGeriYukle(idValue);
            else if (kolonAdi == "colUpdate")
                GuncelleyeHazirla(e.RowIndex, idValue); //buradak rowIndex, tıklanan satırın indexini temsil eder ve GuncelleyeHazirla metoduna iletilir.
        }
        private void Clean()
        {
            txt_Deger.Text = "";
            txt_Id.Text = "";
            check_Deleted.Checked = false;
            GetFilterList();
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
