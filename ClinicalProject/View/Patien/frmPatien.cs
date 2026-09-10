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
using DocumentFormat.OpenXml.Spreadsheet;
using System.Windows.Forms.VisualStyles;
using ClosedXML.Excel;
using System.IO;
using ClinicalProject.View.Patien;

namespace ClinicalProject.View
{
    public partial class frmPatien : Form
    {
        public frmPatien()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetFilterList(string Name, string surname, DateTime BaslangicTarihi, DateTime BitisTarihi,bool checkDateFilter)
        {
            if(Connection.State==ConnectionState.Closed)
            Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_PatienByColumn",Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();

            cmd.Parameters.AddWithValue("@Name", "%" + Name + "%");
            cmd.Parameters.AddWithValue("@Surname", "%" + surname + "%");
            cmd.Parameters.AddWithValue("@DateFiltreActive", checkDateFilter );
            cmd.Parameters.AddWithValue("@BeginDate", BaslangicTarihi);
            cmd.Parameters.AddWithValue("@EndDate", BitisTarihi);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Name"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AllowUserToAddRows = false;
        }
        void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_Patien", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            cmd.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            //m_comDistrict.SelectedIndex = -1; // İlçe seçimini temizler ama içindeki değeri temizlemez , o yüzden aşağıdaki gibi ek bir temizleme yapabiliriz:
            cmb_District.DataSource = null;
            txt_PatienId.Text = "0";
            txt_Name.Focus();
            txt_Name.Select();
        }
        void Delete(int PatienId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_Patien", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatienId", PatienId); // parametre ekler // id'ye id değeri atanır // id değeri fonksiyonun parametresidir
            cmd.ExecuteNonQuery();
            Connection.Close();
        }
        void IlceleriGetir(int cityId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand( "sel_DistrictsByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@cityId", cityId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", 1);
            da.Fill(dt);
            cmb_District.DataSource = dt;
            cmb_District.DisplayMember = "DistrictName";
            cmb_District.ValueMember = "DistrictId";
            cmb_District.SelectedIndex = -1;
            Connection.Close();
        }
        private void CitySelect()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_CityByColumn", Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status",1);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmb_City.DisplayMember = "CityName";
            cmb_City.ValueMember = "CityId";
            cmb_City.DataSource = dt;
            cmb_City.SelectedIndex = -1;
            Connection.Close();
        }
        public void Update()
        {
            if (dataGridView1.SelectedRows[0].Cells["Name"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir Hasta seçin.");
                return;
            }
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand cmd = new SqlCommand("upt_Patien", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", txt_Name.Text);
            cmd.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            cmd.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value);
            cmd.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            cmd.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            cmd.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            cmd.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txt_PatienId.Text));
            cmd.ExecuteNonQuery();
            Connection.Close();
           
        }
        private void m_comCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_City.SelectedValue == null || cmb_City.SelectedValue is DataRowView)
                return;

            int secilenSehirId;
            int cityId = Convert.ToInt32(cmb_City.SelectedValue);

            IlceleriGetir(cityId);
        }
        private void frmPatien_Load(object sender, EventArgs e)
        {
            txt_Name.Focus();
            txt_Name.Select();
            CitySelect();
            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }
        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                bttnExit.PerformClick();
            }
        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            GetFilterList();
        }
        private void m_comCity_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmb_City.SelectedValue == null || cmb_City.SelectedValue is DataRowView)
                return;

            int secilenSehirId;
            int cityId = Convert.ToInt32(cmb_City.SelectedValue);

            IlceleriGetir(cityId);
        }
        private void bttn_Excel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Excel'e aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var WorkBook = new XLWorkbook())
            {
                var worksheet = WorkBook.Worksheets.Add("Patien");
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
                worksheet.Columns().AdjustToContents(); // Sütun genişliklerini otomatik ayarla

                //Kaydetme yeri:Kullanıcıya dosya seçtiriyoruz.
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Dosyası|*.xlsx";  // Sadece Excel dosyası olarak kaydetme seçeneği
                saveDialog.FileName = $"Patien_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"; // Varsayılan dosya adı tarih ve saat ile oluşturulur  
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        WorkBook.SaveAs(saveDialog.FileName);
                        MessageBox.Show("Excel dosyası oluşturuldu.");
                        // Dosyayı Otomatik açmak için (isteğe bağlı)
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
        private void bttnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void chk_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_DateFilter.Checked == true)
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
        private void GetFilterList()
        {
            string Name = txt_SearchName.Text;
            string Surname = txt_SearchSurname.Text;
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            bool checkDateFilter = chk_DateFilter.Checked;
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            GetFilterList(Name, Surname, BaslangicTarihi, BitisTarihi, checkDateFilter);
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.Columns["Name"].HeaderText = "İsim";
            dataGridView1.Columns["Surname"].HeaderText = "Soyisim";
            dataGridView1.Columns["BirthDay"].HeaderText = "Doğum Tarihi";
            dataGridView1.Columns["Phone"].HeaderText = "Telefon";
            dataGridView1.Columns["Adress"].HeaderText = "Adres";
            dataGridView1.Columns["CityName"].HeaderText="Şehir";
            dataGridView1.Columns["DistrictName"].HeaderText="İlçe";
            dataGridView1.Columns["InsertDateTime"].HeaderText="Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText="Güncelleme Tarihi";
        }

        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = null;
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenPatienId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);

                // DataReader yerine DataTable kullanarak veriyi hafızaya alıyoruz
                DataTable dtHasta = new DataTable();
                SqlCommand cmd= new SqlCommand("sel_PatienById", Connection);   
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@PatienId", secilenPatienId);
                da.Fill(dtHasta); // Bağlantı burada açılır, veriyi çeker ve hemen kapanır!
                if (dtHasta.Rows.Count > 0)
                {
                    DataRow satir = dtHasta.Rows[0]; // İlk satırı alıyoruz

                    txt_PatienId.Text = satir["PatienId"].ToString();
                    txt_Name.Text = satir["Name"].ToString();
                    txt_Surname.Text = satir["Surname"].ToString();
                    txt_Phone.Text = satir["Phone"].ToString();
                    txt_Adres.Text = satir["Adress"].ToString();
                    dtp_BirthDay.Value = Convert.ToDateTime(satir["BirthDay"]);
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
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
           
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz hastayı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells["Name"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }
            int id;

            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz hastayı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu hastayı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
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
                    GetFilterList();
                }
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            GetFilterList();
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

            if (Convert.ToInt32(txt_PatienId.Text) > 0)
            {
                Update();
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Save();
            }
            Clean();
            GetFilterList();
        }
    }
}
