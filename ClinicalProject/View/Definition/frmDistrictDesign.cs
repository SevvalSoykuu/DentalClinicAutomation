using DevExpress.Utils;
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
            lbl_City.Text = CityName + " İlçeleri";
            GetFilterList();
            dataGridView1.AllowUserToAddRows = false;
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_DistrictsByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@Status", checkDeleted);
            cmd.Parameters.AddWithValue("@CityId",CityId);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void GetFilterList()
        {
            GetList(!check_Deleted.Checked);
            GridButonlariniEkle();
            GetColumns();
            dataGridView1.Columns["colSil"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";
            
        }
        private void GetColumns()
        {
            dataGridView1.Columns["DistrictId"].Visible = false;
            dataGridView1.Columns["Status"].Visible = false;
            dataGridView1.Columns["CityId"].Visible = false;
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["DistrictName"].HeaderText = "İlçe Adı";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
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
            SqlCommand cmd = new SqlCommand("upt_Districts", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DistrictName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@DistrictId", Convert.ToInt32(txt_Id.Text));
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_Districts", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DistrictName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@CityId", CityId);
            cmd.ExecuteNonQuery();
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
            txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["DistrictName"].Value.ToString();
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
            SqlCommand cmd = new SqlCommand("del_Districts", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", YeniStatus);
            cmd.Parameters.AddWithValue("@DistrictId",id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            Clean();
            if (YeniStatus == 0)
            {
                MessageBox.Show("Kayıt başarıyla Silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kayıt başarıyla geri yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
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
        private void Clean()
        {
            txt_Id.Text = "";
            txt_Deger.Text = "";
            check_Deleted.Checked = false;
            GetFilterList();
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
