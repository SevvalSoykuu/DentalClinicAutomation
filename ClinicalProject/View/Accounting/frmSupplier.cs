using DocumentFormat.OpenXml.Bibliography;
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
    public partial class frmSupplier : Form
    {
        public frmSupplier()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void VerileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"Select Sp.SupplierId As 'SupplierId'
 ,Sp.Name As 'Firma Adı' 
 ,ct.CityName AS 'Şehir'
 ,dt.DistrictName AS 'İlçe'
 ,Sp.DateOfPurchase AS 'Satın Alım Tarihi'
 from Supplier As Sp
 LEFT JOIN City As ct ON  Sp.CityId = ct.CityId
 LEFT JOIN Districts As dt ON Sp.DistrictId = dt.DistrictId
 WHERE Sp.Status =1
And (@CheckDeleted = 1 AND Sp.Status = 0)
OR (@CheckActive = 1 AND Sp.Status = 1)
OR (@CheckDeleted = 0 AND @CheckActive = 0 AND Sp.Status=1)
order by SupplierId DESC", Connection);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["SupplierId"].Visible = false;
        }

        private void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"Insert into Supplier(Name , CityId , DistrictId, DateOfPurchase) Values (@Name , @CityId , @DistrictId, @DateOfPurchase)", Connection);
            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@DateOfPurchase", dtpDate.Value);
            komut.ExecuteNonQuery();
            Connection.Close();

        }

        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Update Supplier Set Name=@Name , CityId=@CityId , DistrictId=@DistrictId, DateOfPurchase=@DateOfPurchase Where SupplierId=@SupplierId", Connection);

            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@DateOfPurchase", dtpDate.Value);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void Delete(int SupplierId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("Update Supplier Set Status = 0 Where SupplierId=@SupplierId ", Connection);
            komut.Parameters.AddWithValue("@SupplierId", SupplierId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void frmSupplier_Load(object sender, EventArgs e)

        {
            CitySelect();
            VerileriGoster();
        }

        private void CitySelect()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter("Select CityId,CityName from City Order By CityName ", Connection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comCity.DataSource = dt;
            comCity.DisplayMember = "CityName";
            comCity.ValueMember = "CityId";
            comCity.SelectedIndex = -1;
            Connection.Close();
        }
        private void getDistricts(int CityId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlCommand komut = new SqlCommand(@"SELECT DistrictId, DistrictName FROM Districts WHERE CityId=@CityId", Connection);
            komut.Parameters.AddWithValue("@CityId", CityId);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);

            comDistrict.DataSource = dt;
            comDistrict.DisplayMember = "DistrictName";
            comDistrict.ValueMember = "DistrictId";
            comDistrict.SelectedIndex = -1;
            Connection.Close();
        }

        private void comCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comCity.SelectedIndex == null)
                return;
            DataRowView row = comCity.SelectedItem as DataRowView;
            if (row == null)
                return;

            int cityId = Convert.ToInt32(row["CityId"]);
            getDistricts(cityId);
        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            //if (dataGridView1.SelectedRows[0].Cells["Name"].Value == DBNull.Value)
            //{
            //    MessageBox.Show("Lütfen geçerli bir Firma seçin.");
            //    return;
            //}
            //if (dataGridView1.SelectedRows.Count == 0)
            //{
            //    MessageBox.Show("Lütfen önce listeden silmek istediğiniz kolonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["SupplierId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz firmayı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
               "Bu firmayı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
               "Silme Onayı",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
           );
            if (secim == DialogResult.Yes)
            {
                try
                {
                    Delete(id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (Connection.State == ConnectionState.Open) Connection.Close();
                }
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
            Connection.Close();
            VerileriGoster();
        }

        private void btn_duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int SecilenSupplierId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["SupplierId"].Value);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Supplier where SupplierId = @SupplierId", Connection);
                da.SelectCommand.Parameters.AddWithValue("@SupplierId", SecilenSupplierId);
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txtSupplierId.Text = satir["SupplierId"].ToString();
                    txtName.Text = satir["Name"].ToString();
                    txtPhone.Text = satir["Phone"].ToString();
                    dtpDate.Value = Convert.ToDateTime(satir["DateOfPurchase"]);
                    if (satir["CityId"] != DBNull.Value)
                    {
                        comCity.SelectedValue = Convert.ToInt32(satir["CityId"]);
                    }
                    if (satir["DistrictId"] != DBNull.Value)
                    {
                        comDistrict.SelectedValue = Convert.ToInt32(satir["DistrictId"]);
                    }
                    MessageBox.Show("Firma bilgileri düzenleme için yüklendi. Lütfen gerekli değişiklikleri yapın ve kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            Clean();
            VerileriGoster();
        }
        private void Clean()
        {
            txtSupplierId.Text = "0";
            txtName.Text = "";
            txtPhone.Text = "";
            comCity.SelectedIndex = -1;
            comDistrict.SelectedIndex = -1;
            dtpDate.Value = DateTime.Now;

        }

        private void Kaydet_bttn_Click(object sender, EventArgs e)
        {
            #region
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz!");
                return;
            }

            if (comCity.SelectedIndex == -1 || comDistrict.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz!");
                return;
            }

            if (dtpDate.Value > DateTime.Now)
            {
                MessageBox.Show("Satın alım tarihi bugünden büyük olamaz!");
                return;
            }

            if (txtPhone.Text.Length < 10 || txtPhone.Text.Length > 12)
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz!");
                return;
            }

            if (!txtPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!");
                return;
            }
            #endregion

            if (Convert.ToInt32(txtSupplierId.Text) > 0)
            {
                Update();
                MessageBox.Show("Firma bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Save();
                MessageBox.Show("Firma başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
            VerileriGoster();
        }

        private void btnSupplierAccounting_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden bir firma seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int SelectedSupplierId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["SupplierId"].Value);
            frmSupplierAccounting frmSupplierAccounting = new frmSupplierAccounting();
            frmSupplierAccounting.SupplierId = SelectedSupplierId;

            frmSupplierAccounting.ShowDialog();
        }

        private void checkActive_CheckedChanged(object sender, EventArgs e)
        {
            if (checkActive.Checked)
            {
                checkDeleted.Checked = false;
            }

        }
        private void checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (checkDeleted.Checked)
            {
                checkActive.Checked = false;
            }
        }
    }
}
