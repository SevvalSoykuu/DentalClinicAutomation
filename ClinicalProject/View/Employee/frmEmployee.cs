using ClinicalProject.View.Accounting;
using ClinicalProject.View.Employee;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View
{
    public partial class frmEmployee : Form
    {
        public frmEmployee()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetFilterList(string Name, string surname,DateTime BaslangicTarihi,DateTime BitisTarihi,bool checkDate,bool checkEmpType)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand cmd = new SqlCommand("sel_EmployeesByColumn", Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType=CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@Name", "%" + Name + "%");
            cmd.Parameters.AddWithValue("@Surname", "%" + surname + "%");
            cmd.Parameters.AddWithValue("@checkDate", checkDate);
            cmd.Parameters.AddWithValue("@checkEmpType", checkEmpType);
            cmd.Parameters.AddWithValue("@BeginTime", BaslangicTarihi);
            cmd.Parameters.AddWithValue("@EndTime", BitisTarihi);
            cmd.Parameters.AddWithValue("@EmployeeTypeId", cmb_EmpType.SelectedValue);
            
            da.Fill(dt);
            Connection.Close();
            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Name"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            dataGridView1.DataSource = dt;
        }
        void Insert()
        {
            if (Connection.State == ConnectionState.Closed)   Connection.Open();

            SqlCommand cmd = new SqlCommand("insert_Employees", Connection);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            cmd.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.Parameters.AddWithValue("@EmployeeTypeId", cmb_EmployeeType.SelectedValue);
            cmd.ExecuteNonQuery();

            Connection.Close();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txt_SearchName.Text = string.Empty;
            txt_SearchSurname.Text = string.Empty;
            txt_Name.Text = string.Empty;
            txt_Surname.Text = string.Empty;
            txt_Phone.Text = string.Empty;
            dtp_BirthDay.Value = DateTime.Now;
            txt_Adres.Text = string.Empty;
            cmb_City.SelectedIndex = -1;
            cmb_District.DataSource = null;
            cmb_EmployeeType.SelectedIndex = -1;
            txtCustomerId.Text = "0";

            txt_Name.Focus();
            txt_Name.Select(); // İmleci her seferinde adı yazılacak alana getirir.
        }
        void Delete(int EmployeeId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand cmd = new SqlCommand("del_Employees", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        void GetDistricts(int CityId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("sel_DistrictsByColumn", Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CityId", CityId);
            cmd.Parameters.AddWithValue("@Status",1);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            cmb_District.DataSource = dt;
            cmb_District.DisplayMember = "DistrictName";
            cmb_District.ValueMember = "DistrictId";
            cmb_District.SelectedIndex = -1;
            Connection.Close();
        }
        private void CitySelect()
        {
            if (Connection.State == ConnectionState.Closed)  Connection.Open();
 
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("sel_CityByColumn",Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status",1);
            da.Fill(dt);
            cmb_City.DataSource = null;
            cmb_City.DataSource = dt;        // 1. önce DataSource
            cmb_City.DisplayMember = "CityName";  // 2. sonra DisplayMember
            cmb_City.ValueMember = "CityId";  // 3. en son ValueMember
            cmb_City.SelectedIndex = -1;
            Connection.Close();
        }
        public void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_Employees", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.Parameters.AddWithValue("@EmployeeTypeId", cmb_EmployeeType.SelectedValue);
            cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(txtCustomerId.Text));
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            GetFilterList();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void frmEmployee_Load(object sender, EventArgs e)
        {
            txt_Name.Focus();
            txt_Name.Select();
            cmb_EmployeeType.SelectedIndex = -1;
            CitySelect();
            GetEmployeeType();
            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }
        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void GetEmployeeType()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select TypeName,EmployeeTypeId from EmployeeTypes order by EmployeeTypeId", Connection);
            da.Fill(dt);
            cmb_EmployeeType.DataSource = null;
            cmb_EmployeeType.DataSource = dt.Copy();
            cmb_EmployeeType.DisplayMember = "TypeName";
            cmb_EmployeeType.ValueMember = "EmployeeTypeId";

            cmb_EmpType.DataSource = null;
            cmb_EmpType.DataSource = dt.Copy();
            cmb_EmpType.DisplayMember = "TypeName";
            cmb_EmpType.ValueMember = "EmployeeTypeId";
            Connection.Close();
        }
        private void bttn_ExceldeAc_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Excel'e aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var WorkBook = new XLWorkbook())
            {
                var worksheet = WorkBook.Worksheets.Add("Employees");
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
                saveDialog.Filter = "Excel Dosyası|*.xlsx";  // Sadece Excel dosyası olarak kaydetme seçeneği
                saveDialog.FileName = $"Employees_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"; // Varsayılan dosya adı tarih ve saat ile oluşturulur  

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
        private void check_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked == true)
            {
                dtp_BeginTime.Enabled = true;
                dtp_EndTime.Enabled = true;
            }
            else
            {
                dtp_BeginTime.Enabled = false;
                dtp_EndTime.Enabled = false;
            }
        }
        private void check_EmployeeType_CheckedChanged(object sender, EventArgs e)
        {
            if (check_EmployeeType.Checked)
            {
                cmb_EmpType.Visible = true;
                cmb_EmployeeType.SelectedIndex = 0;
            }
            else
            {
                cmb_EmpType.Visible = false;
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
            GetDistricts(cityId);
        }
        private void GetFilterList()
        {
            string Name = txt_SearchName.Text;
            string Surname = txt_SearchSurname.Text;
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            bool checkDate = check_DateFilter.Checked;
            bool checkEmpType = check_EmployeeType.Checked;
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            GetFilterList(Name, Surname, BaslangicTarihi, BitisTarihi, checkDate, checkEmpType);
            GetColumns();
        }

        private void GetColumns()
        {
            dataGridView1.Columns["EmployeeId"].Visible = false;
            dataGridView1.Columns["Name"].HeaderText = "İsim";
            dataGridView1.Columns["Surname"].HeaderText = "Soyisim";
            dataGridView1.Columns["Phone"].HeaderText = "Telefon";
            dataGridView1.Columns["Adress"].HeaderText = "Adres";
            dataGridView1.Columns["TypeName"].HeaderText = "Çalışan Tipi";
            dataGridView1.Columns["CityName"].HeaderText = "Şehir";
            dataGridView1.Columns["DistrictName"].HeaderText = "İlçe";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
           
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = null;
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            #region Validasyon Kontrolleri
            //Validasyon: Ad, Soyad ve Telefon alanlarının boş olup olmadığını kontrol ediyoruz. Eğer herhangi biri boşsa, kullanıcıya uyarı veriyoruz ve işlemi durduruyoruz.
            if (string.IsNullOrWhiteSpace(txt_Name.Text) || string.IsNullOrWhiteSpace(txt_Surname.Text) || string.IsNullOrWhiteSpace(txt_Phone.Text))
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz!");
                return;
            }

            if (cmb_City.SelectedIndex == -1 || cmb_District.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz!");
                return;
            }

            if (dtp_BirthDay.Value > DateTime.Now)
            {
                MessageBox.Show("Doğum tarihi bugünden büyük olamaz!");
                return;
            }

            if (txt_Phone.Text.Length < 10 || txt_Phone.Text.Length > 12)
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz!");
                return;
            }

            if (!txt_Phone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!");
                return;
            }

            if (txt_Name.Text.Length > 50 || txt_Surname.Text.Length > 50)
            {
                MessageBox.Show("Ad ve soyad 50 karakteri geçemez!");
                return;
            }
            #endregion

            if (Convert.ToInt32(txtCustomerId.Text) > 0)
            {
                Update();
            }
            else
            {
                Insert();
            }
            Clean();
            GetFilterList();
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells["Name"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz kolonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id;
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz Çalışanı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu Çalışanı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (secim == DialogResult.Yes)
            {
                try
                {
                    //MessageBox.Show(id.ToString());
                    Delete(id);
                    GetFilterList();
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
            Connection.Close();
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells["Name"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenEmployeeId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeId"].Value);

                DataTable dtEmployee = new DataTable();
                SqlCommand cmd = new SqlCommand("sel_EmployeeById", Connection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", secilenEmployeeId);
                da.Fill(dtEmployee);
                if (dtEmployee.Rows.Count > 0)
                {
                    DataRow satir = dtEmployee.Rows[0];
                    txtCustomerId.Text = satir["EmployeeId"].ToString();
                    txt_Name.Text = satir["Name"].ToString();
                    txt_Surname.Text = satir["Surname"].ToString();
                    txt_Phone.Text = satir["Phone"].ToString();
                    txt_Adres.Text = satir["Adress"].ToString();
                    dtp_BirthDay.Value = Convert.ToDateTime(satir["BirthDay"]);
                    cmb_EmployeeType.SelectedValue = satir["EmployeeTypeId"];
                    if (satir["CityId"] != DBNull.Value)
                    {
                        cmb_City.SelectedValue = satir["CityId"];
                    }
                    if (satir["DistrictId"] != DBNull.Value)
                    {
                        cmb_District.SelectedValue = satir["DistrictId"];
                    }
                    MessageBox.Show("Hasta bilgileri başarıyla getirildi.");
                }
            }
            Connection.Close();
        }
        private void btn_frmEmployeeAccounting_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden bir çalışan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int SelectedEmployeeId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeId"].Value);
            frmEmployeeAccounting frmEmployeeAccounting = new frmEmployeeAccounting();
            frmEmployeeAccounting.EmployeeId = SelectedEmployeeId;
            frmEmployeeAccounting.ShowDialog();
        }
    }
}
