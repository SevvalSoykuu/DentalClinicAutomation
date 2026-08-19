using ClosedXML.Excel;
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
,Sp.Phone AS 'Telefon'
,Sp.InsertDateTime AS 'Kayıt Tarihi'    
,Sp.UpdateDateTime AS 'Güncelleme Tarihi'
 from Supplier As Sp
 LEFT JOIN City As ct ON  Sp.CityId = ct.CityId
 LEFT JOIN Districts As dt ON Sp.DistrictId = dt.DistrictId
 WHERE (@CheckDeleted = 1 AND Sp.Status = 0)
OR (@CheckActive = 1 AND Sp.Status = 1)
OR (@CheckDeleted = 0 AND @CheckActive = 0 AND Sp.Status=1)
order by SupplierId DESC", Connection);

            da.SelectCommand.Parameters.AddWithValue("@CheckDeleted", checkDeleted.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@CheckActive", checkActive.Checked ? 1 : 0);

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

            SqlCommand komut = new SqlCommand(@"Insert into Supplier(Name , CityId , DistrictId,Phone) Values (@Name , @CityId , @DistrictId,@Phone)", Connection);
            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@Phone", txtPhone.Text);
            komut.ExecuteNonQuery();
            Connection.Close();

        }

        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Update Supplier Set Name=@Name , CityId=@CityId , DistrictId=@DistrictId, Phone=@Phone,UpdateDateTime=@UpdateDateTime Where SupplierId=@SupplierId", Connection);
            komut.Parameters.AddWithValue("@SupplierId", txtSupplierId.Text);
            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@Phone", txtPhone.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);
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
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
                return;
            }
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
            VerileriGoster();
        }
        private void checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (checkDeleted.Checked)
            {
                checkActive.Checked = false;
            }
            VerileriGoster();
        }

        private void btn_ExceldeAc_Click(object sender, EventArgs e)
        {

            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Excel'e aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var WorkBook = new XLWorkbook())
            {
                var worksheet = WorkBook.Worksheets.Add("Supplier");
                for (int colmn = 0; colmn < dataGridView1.Columns.Count; colmn++)
                {
                    worksheet.Cell(1, colmn + 1).Value = dataGridView1.Columns[colmn].HeaderText;
                    worksheet.Cell(1, colmn + 1).Style.Font.Bold = true;
                }

                for (int row = 0; row < dataGridView1.Rows.Count; row++)
                {
                    if (dataGridView1.Rows[row].IsNewRow) continue;

                    for (int colmn = 0; colmn < dataGridView1.Columns.Count; colmn++)
                    {
                        var cellValue = dataGridView1.Rows[row].Cells[colmn].Value;
                        worksheet.Cell(row + 2, colmn + 1).Value = cellValue?.ToString() ?? "";
                    }
                }
                worksheet.Columns().AdjustToContents();


                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Dosyası|*.xlsx";
                saveDialog.FileName = $"Supplier_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";


                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        WorkBook.SaveAs(saveDialog.FileName);
                        MessageBox.Show("Excel dosyası oluşturuldu.");

                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya kaydedilemedi: " + ex.Message);
                    }
                }
            }
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection(); // Clear selection yazmamızın sebebi : 
            dataGridView1.DataSource = null;
        }

        private void bttnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
