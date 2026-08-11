using ClinicalProject.View.Accounting;
using ClinicalProject.View.Employee;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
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

        private void VerileriGoster(string Name, string surname)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlDataAdapter da = new SqlDataAdapter(@"Select 
 Emp.EmployeeId As 'EmployeeId'
,Emp.Name As 'İsim'
,Emp.Surname As 'Soyisim'
,Emp.Phone As 'Telefon Numarası'
,Emp.BirthDay As 'Doğum Tarihi'
,Emp.Adress As 'Adres'
,ct.CityName As 'Şehir'
,dt.DistrictName As 'İlçe'
,ET.TypeName As 'Personel Tipi'
,Emp.InsertDateTime As 'Kayıt Tarihi'   
,Emp.UpdateDateTime As 'Güncelleme Tarihi'
From Employees As Emp
Left Join City As ct On Emp.CityId= ct.CityId
Left join Districts As dt On Emp.DistrictId =dt.DistrictId
Left JOIN EmployeeTypes As ET On Emp.EmployeeTypeId = ET.EmployeeTypeId
where Emp.Status =1
AND (@name = '' OR Emp.Name LIKE @name)
AND (@surname = '' OR Emp.Surname LIKE @surname)
AND(@DateFiltreAktif = 0 OR emp.InsertDateTime BETWEEN @BaslangicTarihi AND @BitisTarihi)
AND(@EmployeeTypeFilterAktif=0 OR ET.EmployeeTypeId = @EmployeeTypeId)
Order By EmployeeId asc", Connection);

            DataTable dt = new DataTable();

            da.SelectCommand.Parameters.AddWithValue("@name", "%" + Name + "%");
            da.SelectCommand.Parameters.AddWithValue("@surname", "%" + surname + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFiltreAktif", m_checkDateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@EmployeeTypeFilterAktif",chck_EmployeeType.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", dtp_BeginTime.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", dtp_EndTime.Value.Date.AddDays(1).AddTicks(-1));
            da.SelectCommand.Parameters.AddWithValue("@EmployeeTypeId",cmb_EmpType.SelectedValue);
            da.Fill(dt);
            Connection.Close();


            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["İsim"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["EmployeeId"].Visible = false;
        }

        void Save()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand("Insert into Employees (Name,Surname,BirthDay,Phone,Adress,CityId,DistrictId,EmployeeTypeId) Values (@Name,@Surname,@BirthDay,@Phone,@Adress,@CityId,@DistrictId,@EmployeeTypeId)", Connection);
            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@Surname", txtSurname.Text);
            komut.Parameters.AddWithValue("@BirthDay", m_dtBirthDay.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@Phone", txtPhone.Text);
            komut.Parameters.AddWithValue("@Adress", txtAdres.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@EmployeeTypeId", cmb_EmployeeType.SelectedValue);
            komut.ExecuteNonQuery();

            Connection.Close();
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txtSearchName.Text = string.Empty;
            txtSearchSurname.Text = string.Empty;
            txtName.Text = string.Empty;
            txtSurname.Text = string.Empty;
            txtPhone.Text = string.Empty;
            m_dtBirthDay.Value = DateTime.Now;
            txtAdres.Text = string.Empty;
            comCity.SelectedIndex = -1;
            comDistrict.DataSource = null;
            cmb_EmployeeType.SelectedIndex = -1;
            txtCustomerId.Text = "0";

            txtName.Focus();
            txtName.Select(); // İmleci her seferinde adı yazılacak alana getirir.
        }

        void KayitSil(int EmployeeId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand("Update Employees Set Status =0  where EmployeeId = @EmployeeId", Connection);
            komut.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        void GetDistricts(int CityId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            DataTable dt = new DataTable();
            SqlCommand komut = new SqlCommand("Select DistrictId,DistrictName from Districts where CityId =@CityId", Connection);
            komut.Parameters.AddWithValue("@CityId", CityId);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);

            comDistrict.DataSource = dt;
            comDistrict.DisplayMember = "DistrictName";
            comDistrict.ValueMember = "DistrictId";
            comDistrict.SelectedIndex = -1;
            Connection.Close();

        }
        private void CitySelect()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT CityId, CityName FROM City ORDER BY CityName", Connection);
            da.Fill(dt);
            comCity.DataSource = null;
            comCity.DataSource = dt;        // 1. önce DataSource
            comCity.DisplayMember = "CityName";  // 2. sonra DisplayMember
            comCity.ValueMember = "CityId";  // 3. en son ValueMember

            comCity.SelectedIndex = -1;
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
            GetDistricts(cityId);
        }
        public void Update()
        {

            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand("UPDATE Employees SET Name=@Name, Surname=@Surname, Phone=@Phone, BirthDay=@BirthDay,Adress=@Adress,CityId=@CityId,DistrictId=@DistrictId ,EmployeeTypeId=@EmployeeTypeId,UpdateDateTime = @UpdateDateTime WHERE EmployeeId = @id ", Connection);
            komut.Parameters.AddWithValue("@Name", txtName.Text);
            komut.Parameters.AddWithValue("@Surname", txtSurname.Text);
            komut.Parameters.AddWithValue("@Phone", txtPhone.Text);
            komut.Parameters.AddWithValue("@BirthDay", m_dtBirthDay.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@Adress", txtAdres.Text);
            komut.Parameters.AddWithValue("@CityId", comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@EmployeeTypeId", cmb_EmployeeType.SelectedValue);
            komut.Parameters.AddWithValue("@id", Convert.ToInt32(txtCustomerId.Text));
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);

            komut.ExecuteNonQuery();
            Connection.Close();
            VerileriGoster(txtSearchName.Text, txtSearchSurname.Text);
        }
        private void frmEmployee_Load(object sender, EventArgs e)
        {
            txtName.Focus();
            txtName.Select();
            CitySelect();
            GetPersonelType();
        }

    
        private void Kaydet_bttn_Click_1(object sender, EventArgs e)
        {
            #region Validasyon Kontrolleri
            //Validasyon: Ad, Soyad ve Telefon alanlarının boş olup olmadığını kontrol ediyoruz. Eğer herhangi biri boşsa, kullanıcıya uyarı veriyoruz ve işlemi durduruyoruz.
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSurname.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz!");
                return;
            }

            if (comCity.SelectedIndex == -1 || comDistrict.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz!");
                return;
            }

            if (m_dtBirthDay.Value > DateTime.Now)
            {
                MessageBox.Show("Doğum tarihi bugünden büyük olamaz!");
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

            if (txtName.Text.Length > 50 || txtSurname.Text.Length > 50)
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
                Save();
            }
            Clean();
            VerileriGoster(txtSearchName.Text, txtSearchSurname.Text);
        }
        private void btn_Sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["İsim"].Value == DBNull.Value)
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
                    KayitSil(id);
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
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            VerileriGoster(txtSearchName.Text, txtSearchSurname.Text);
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = null;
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

        private void btnfrmEmployeeAccounting_Click(object sender, EventArgs e)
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
        private void GetPersonelType()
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

        private void m_checkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkDateFilter.Checked == true)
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
        private void KategorileriYukle()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    " Select EmployeeTypeId ,TypeName from EmployeeTypes  Where Status=1 Order By EmployeeTypeId Asc", conn);
                da.Fill(dt);
            }

            cmb_EmployeeType.DataSource = null;
            cmb_EmployeeType.DataSource = dt;
            cmb_EmployeeType.DisplayMember = "TypeName";
            cmb_EmployeeType.ValueMember = "EmployeeTypeId";
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

            var config = new LookupConfig(
         tableName: "EmployeeTypes",
         idColumn: "EmployeeTypeId",
         nameColumn: "TypeName",
         statusColumn: "Status",
         title: "Çalışan Kategorileri",
         fieldLabel: "Çalışan Kategorisi");

            using (var frm = new frmLookupEditor(config))
                frm.ShowDialog();

            KategorileriYukle();
        }

        private void duzenle_bttn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["İsim"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenEmployeeId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["EmployeeId"].Value);

                DataTable dtEmployee = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Employees where EmployeeId = @id", Connection);
                da.SelectCommand.Parameters.AddWithValue("@id", secilenEmployeeId);

                da.Fill(dtEmployee);

                if (dtEmployee.Rows.Count > 0)
                {
                    DataRow satir = dtEmployee.Rows[0];

                    txtCustomerId.Text = satir["EmployeeId"].ToString();
                    txtName.Text = satir["Name"].ToString();
                    txtSurname.Text = satir["Surname"].ToString();
                    txtPhone.Text = satir["Phone"].ToString();
                    txtAdres.Text = satir["Adress"].ToString();
                    m_dtBirthDay.Value = Convert.ToDateTime(satir["BirthDay"]);

                    if (satir["CityId"] != DBNull.Value)
                    {
                        comCity.SelectedValue = satir["CityId"];
                    }
                    // İlçe atamasını yapıyoruz
                    if (satir["DistrictId"] != DBNull.Value)
                    {
                        comDistrict.SelectedValue = satir["DistrictId"];
                    }
                    MessageBox.Show("Hasta bilgileri başarıyla getirildi.");
                }
            }
            Connection.Close();
        }

        private void chck_EmployeeType_CheckedChanged(object sender, EventArgs e)
        {
            if (chck_EmployeeType.Checked)
            { cmb_EmpType.Visible = true; }
            else
            {
                cmb_EmpType.Visible = false;
            }
        }
    }
}
