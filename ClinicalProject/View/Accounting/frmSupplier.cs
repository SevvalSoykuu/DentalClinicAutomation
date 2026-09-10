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
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_SupplierByColumn",Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Status", !checkDeleted);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_Supplier", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.ExecuteNonQuery();
            Connection.Close();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();

            SqlCommand cmd = new SqlCommand("upt_Supplier", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SupplierId", txt_SupplierId.Text);
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);
            cmd.ExecuteNonQuery();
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
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void frmSupplier_Load(object sender, EventArgs e)
        {
            
            CitySelect();
            GetList(check_Deleted.Checked);
            GetColumns();
            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }

        private void GetColumns()
        {
            dataGridView1.Columns["SupplierId"].Visible = false;
            dataGridView1.Columns["Name"].HeaderText = "Firma Adı";
            dataGridView1.Columns["Phone"].HeaderText = "Telefon";
            dataGridView1.Columns["CityName"].HeaderText = "Şehir";
            dataGridView1.Columns["DistrictName"].HeaderText = "İlçe";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncellenme Tarihi";
        }

        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void CitySelect()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_CityByColumn",Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", 1);
            cmd.CommandType=CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmb_City.DataSource = dt;
            cmb_City.DisplayMember = "CityName";
            cmb_City.ValueMember = "CityId";
            cmb_City.SelectedIndex = -1;
            Connection.Close();
        }
        private void getDistricts(int CityId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
           
            SqlCommand cmd = new SqlCommand("sel_DistrictsByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", 1);
            cmd.Parameters.AddWithValue("@CityId", CityId);

            DataTable dt = new DataTable();
            da.Fill(dt);
            cmb_District.DataSource = dt;
            cmb_District.DisplayMember = "DistrictName";
            cmb_District.ValueMember = "DistrictId";
            cmb_District.SelectedIndex = -1;
            Connection.Close();
        }
        private void Clean()
        {
            txt_SupplierId.Text = "0";
            txt_Name.Text = "";
            txt_Phone.Text = "";
            cmb_City.SelectedIndex = -1;
            cmb_District.SelectedIndex = -1;
            dtp_Date.Value = DateTime.Now;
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
        private void cmb_City_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_City.SelectedIndex == null)
                return;
            DataRowView row = cmb_City.SelectedItem as DataRowView;
            if (row == null)
                return;

            int cityId = Convert.ToInt32(row["CityId"]);
            getDistricts(cityId);
        }
        private void btn_SupplierAccounting_Click(object sender, EventArgs e)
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
        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked);
            GetColumns();
        }
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection(); // Clear selection yazmamızın sebebi : 
            dataGridView1.DataSource = null;
        }
        private void btn_Edit_Click(object sender, EventArgs e)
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
                SqlCommand cmd = new SqlCommand("sel_SupplierById", Connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@SupplierId", SecilenSupplierId);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_SupplierId.Text = satir["SupplierId"].ToString();
                    txt_Name.Text = satir["Name"].ToString();
                    txt_Phone.Text = satir["Phone"].ToString();
                    if (satir["CityId"] != DBNull.Value)
                    {
                        cmb_City.SelectedValue = Convert.ToInt32(satir["CityId"]);
                    }
                    if (satir["DistrictId"] != DBNull.Value)
                    {
                        cmb_District.SelectedValue = Convert.ToInt32(satir["DistrictId"]);
                    }
                    MessageBox.Show("Firma bilgileri düzenleme için yüklendi. Lütfen gerekli değişiklikleri yapın ve kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["SupplierId"].Value ==DBNull.Value)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz firmayı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz firmayı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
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
            GetList(check_Deleted.Checked);
            GetColumns();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            #region
            if (string.IsNullOrWhiteSpace(txt_Name.Text) || string.IsNullOrWhiteSpace(txt_Phone.Text))
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz!");
                return;
            }

            if (cmb_City.SelectedIndex == -1 || cmb_District.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz!");
                return;
            }

            if (dtp_Date.Value > DateTime.Now)
            {
                MessageBox.Show("Satın alım tarihi bugünden büyük olamaz!");
                return;
            }

            if (txt_Phone.Text.Length < 9 || txt_Phone.Text.Length > 13)
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz!");
                return;
            }

            if (!txt_Phone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!");
                return;
            }
            #endregion

            Save();
        }
        private void Save()
        {
            if (Convert.ToInt32(txt_SupplierId.Text) > 0)
            {
                Update();
                MessageBox.Show("Firma bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Insert();
                MessageBox.Show("Firma başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Clean();
            GetList(check_Deleted.Checked);
            GetColumns();
        }

        private void btn_List_Click(object sender, EventArgs e)
        {
            GetList(check_Deleted.Checked);
            GetColumns();
        }
    }
}
