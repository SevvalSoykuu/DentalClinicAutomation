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

        private void VerileriGoster(string Name, string surname, DateTime BaslangicTarihi, DateTime BitisTarihi)
        {
            if(Connection.State==ConnectionState.Closed)
            Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select pt.PatienId 
,pt.Name AS 'İsim'
,pt.Surname As 'Soyisim'
,pt.Phone AS 'Telefon Numarası'
,pt.BirthDay As 'Doğum Tarihi'
,pt.Adress AS 'Adres'
,ct.CityName  AS 'İl'
,dst.DistrictName 'İlçe'
,pt.InsertDateTime 'Kayıt Tarihi'
,pt.UpdateDateTime 'Güncelleme Tarihi'
From Patien As pt
Left Join  City As ct On ct.CityId = pt.CityId
Left join Districts As dst On dst.DistrictId =	pt.DistrictId
where pt.Status =1
AND (@p_name = '' OR pt.Name LIKE @p_name)
AND (@p_surname = '' OR pt.Surname LIKE @p_surname)
AND (@DateFiltreActive = 0 OR pt.InsertDateTime BETWEEN @BaslangicTarihi AND @BitisTarihi)
Order by PatienId desc ", Connection);
            DataTable dt = new DataTable();

            da.SelectCommand.Parameters.AddWithValue("@p_name", "%" + Name + "%");
            da.SelectCommand.Parameters.AddWithValue("@p_surname", "%" + surname + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFiltreActive", chk_DateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", BaslangicTarihi);
            da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", BitisTarihi);
            da.Fill(dt);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            Connection.Close();

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["İsim"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
        }
        void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("Insert into Patien (Name,Surname,BirthDay,Phone,Adress,CityId,DistrictId) Values (@Name,@Surname,@BirthDay,@Phone,@Adress,@CityId,@DistrictId)", Connection);
            komut.Parameters.AddWithValue("@Name", txt_Name.Text);
            komut.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            komut.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            komut.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            komut.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);

            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        void KayitSil(int PatienId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("Update Patien Set Status =0 where PatienId =@PatienId", Connection);
            komut.Parameters.AddWithValue("@PatienId", PatienId); // parametre ekler // id'ye id değeri atanır // id değeri fonksiyonun parametresidir
            komut.ExecuteNonQuery();
            Connection.Close();
        }
        void IlceleriGetir(int cityId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            DataTable dt = new DataTable();

            SqlCommand komut = new SqlCommand(
                "SELECT DistrictId, DistrictName FROM Districts WHERE CityId=@CityId",
                Connection);

            komut.Parameters.AddWithValue("@cityId", cityId);

            SqlDataAdapter da = new SqlDataAdapter(komut);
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
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT CityId, CityName FROM City ORDER BY CityName", Connection);
            da.Fill(dt);
            cmb_City.DisplayMember = "CityName";
            cmb_City.ValueMember = "CityId";
            cmb_City.DataSource = dt;
            cmb_City.SelectedIndex = -1;
            Connection.Close();
        }
        public void Update()
        {
            if (dataGridView1.SelectedRows[0].Cells["İsim"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir Hasta seçin.");
                return;
            }
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            string sorgu = "Update Patien Set Name=@Name, Surname=@Surname, BirthDay=@BirthDay, Phone=@Phone, Adress=@Adress, CityId=@CityId, DistrictId=@DistrictId,UpdateDateTime=@UpdateDateTime where PatienId = @id";

            SqlCommand komut = new SqlCommand(sorgu, Connection);
            komut.Parameters.AddWithValue("@Name", txt_Name.Text);
            komut.Parameters.AddWithValue("@Surname", txt_Surname.Text);
            komut.Parameters.AddWithValue("@BirthDay", dtp_BirthDay.Value);
            komut.Parameters.AddWithValue("@Phone", txt_Phone.Text);
            komut.Parameters.AddWithValue("@Adress", txt_Adres.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.Parameters.AddWithValue("@CityId", cmb_City.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", cmb_District.SelectedValue);
            komut.Parameters.AddWithValue("@id", Convert.ToInt32(txt_PatienId.Text));

            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = null;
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

        private void btn_Kaydet_Click(object sender, EventArgs e)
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
            }
            else
            {
                Save();
            }
            Clean();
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

                    KayitSil(id);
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
        }

        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenPatienId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);

                // DataReader yerine DataTable kullanarak veriyi hafızaya alıyoruz
                DataTable dtHasta = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Patien where PatienId = @id", Connection);
                da.SelectCommand.Parameters.AddWithValue("@id", secilenPatienId);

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

        private void GetFilterList()
        {
            string Name = txt_SearchName.Text;
            string Surname = txt_SearchSurname.Text;
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            VerileriGoster(Name, Surname, BaslangicTarihi, BitisTarihi);
        }

    }
}
