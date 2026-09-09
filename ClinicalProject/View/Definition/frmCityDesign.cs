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
    public partial class frmCityDesign : Form
    {
        public frmCityDesign()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_CityByColumn", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", checkDeleted);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
           
        }
        private void GridButonlariniGoster()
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
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_City", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CityName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@CityId", Convert.ToInt32(txt_Id.Text));
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void frmCityDesign_Load(object sender, EventArgs e)
        {
            GetFilterList();
            dataGridView1.AllowUserToAddRows = false;
        }
        private void GetFilterList()
        {
            GetList(!check_Deleted.Checked);
            GridButonlariniGoster();
            dataGridView1.Columns["colSil"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colSil"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";
           
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["CityId"].Visible = false;
            dataGridView1.Columns["Status"].Visible = false;
            dataGridView1.Columns["CityName"].HeaderText = "Şehir Adı";
            dataGridView1.Columns["InsertDateTime"].Visible = false;
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }
        private void SilveyaGeriYukle(int id)
        {
            bool silinenlerGosteriliyor = check_Deleted.Checked;
            int yenistatus = silinenlerGosteriliyor ? 1 : 0;
            string mesaj = silinenlerGosteriliyor ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_City", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NewStatus", yenistatus);
            cmd.Parameters.AddWithValue("@CityId", id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            GetFilterList();
        }
        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("şehir ismi boş olamaz.");
                return;
            }
            Update();
            Clean();
        }
      
        private void GuncelleyeHazırla(int rowIndex, int id)
        {
            txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["CityName"].Value.ToString();
            txt_Id.Text = id.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["CityId"].Value) != null ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["CityId"].Value) : 0;
            string ColumnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (ColumnName == "colSil")
                SilveyaGeriYukle(id);
            else if (ColumnName == "colGuncelle")
                GuncelleyeHazırla(e.RowIndex, id);
        }

        private void bttn_IlceleriDuzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen bir şehir seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);return;
            }
            int selectedCityId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["CityId"].Value);
            string selectedCityName = dataGridView1.SelectedRows[0].Cells["CityName"].Value.ToString();
            frmDistrictDesign frmDistrictDesign = new frmDistrictDesign();
            frmDistrictDesign.CityId = selectedCityId;
            frmDistrictDesign.CityName = selectedCityName;
            frmDistrictDesign.ShowDialog();
        }


        private void Clean()
        {
            txt_Deger.Text = "";
            check_Deleted.Checked = false;
            txt_Id.Text = "";
            GetFilterList();
        }

        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
