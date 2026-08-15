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
        SqlConnection Baglanti = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void VerileriGoster(string Name, string surname, DateTime BaslangicTarihi, DateTime BitisTarihi)
        {
            Baglanti.Open();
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
AND (@DateFiltreAktif = 0 OR pt.InsertDateTime BETWEEN @BaslangicTarihi AND @BitisTarihi)
Order by PatienId desc ", Baglanti);
            DataTable dt = new DataTable();

            da.SelectCommand.Parameters.AddWithValue("@p_name", "%" + Name + "%");
            da.SelectCommand.Parameters.AddWithValue("@p_surname", "%" + surname + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFiltreAktif", m_checkDateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", BaslangicTarihi);
            da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", BitisTarihi);
            da.Fill(dt);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            Baglanti.Close();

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
            Baglanti.Open();
            SqlCommand komut = new SqlCommand("Insert into Patien (Name,Surname,BirthDay,Phone,Adress,CityId,DistrictId) Values (@Name,@Surname,@BirthDay,@Phone,@Adress,@CityId,@DistrictId)", Baglanti);
            komut.Parameters.AddWithValue("@Name", m_txtName.Text);
            komut.Parameters.AddWithValue("@Surname", m_txtSurname.Text);
            komut.Parameters.AddWithValue("@BirthDay", m_dtBirthDay.Value.ToString("yyyy-MM-dd"));
            komut.Parameters.AddWithValue("@Phone", m_txtPhone.Text);
            komut.Parameters.AddWithValue("@Adress", m_txtAdres.Text);
            komut.Parameters.AddWithValue("@CityId", m_comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", m_comDistrict.SelectedValue);

            komut.ExecuteNonQuery();
            Baglanti.Close();
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            m_txtSearchName.Text = string.Empty;
            m_txtSearchSurname.Text = string.Empty;
            m_txtName.Text = string.Empty;
            m_txtSurname.Text = string.Empty;
            m_txtPhone.Text = string.Empty;
            m_dtBirthDay.Value = DateTime.Now;
            m_txtAdres.Text = string.Empty;
            m_comCity.SelectedIndex = -1;
            //m_comDistrict.SelectedIndex = -1; // İlçe seçimini temizler ama içindeki değeri temizlemez , o yüzden aşağıdaki gibi ek bir temizleme yapabiliriz:
            m_comDistrict.DataSource = null;
            m_txtPatienId.Text = "0";
            m_txtName.Focus();
            m_txtName.Select();
        }
        void KayitSil(int PatienId)
        {
            Baglanti.Open();
            SqlCommand komut = new SqlCommand("Update Patien Set Status =0 where PatienId =@PatienId", Baglanti);
            komut.Parameters.AddWithValue("@PatienId", PatienId); // parametre ekler // id'ye id değeri atanır // id değeri fonksiyonun parametresidir
            komut.ExecuteNonQuery();
            Baglanti.Close();
        }


        void IlceleriGetir(int cityId)
        {
            if (Baglanti.State == ConnectionState.Closed)
                Baglanti.Open();

            DataTable dt = new DataTable();

            SqlCommand komut = new SqlCommand(
                "SELECT DistrictId, DistrictName FROM Districts WHERE CityId=@CityId",
                Baglanti);

            komut.Parameters.AddWithValue("@cityId", cityId);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);

            m_comDistrict.DataSource = dt;
            m_comDistrict.DisplayMember = "DistrictName";
            m_comDistrict.ValueMember = "DistrictId";
            m_comDistrict.SelectedIndex = -1;

            Baglanti.Close();
        }

        private void CitySelect()
        {
            Baglanti.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT CityId, CityName FROM City ORDER BY CityName", Baglanti);
            da.Fill(dt);

            m_comCity.DisplayMember = "CityName";
            m_comCity.ValueMember = "CityId";

            m_comCity.DataSource = dt;

            m_comCity.SelectedIndex = -1;
            Baglanti.Close();
        }

        public void Update()
        {
            if (dataGridView1.SelectedRows[0].Cells["İsim"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir Hasta seçin.");
                return;
            }

            Baglanti.Open();

            string sorgu = "Update Patien Set Name=@Name, Surname=@Surname, BirthDay=@BirthDay, Phone=@Phone, Adress=@Adress, CityId=@CityId, DistrictId=@DistrictId,UpdateDateTime=@UpdateDateTime where PatienId = @id";

            SqlCommand komut = new SqlCommand(sorgu, Baglanti);
            komut.Parameters.AddWithValue("@Name", m_txtName.Text);
            komut.Parameters.AddWithValue("@Surname", m_txtSurname.Text);
            komut.Parameters.AddWithValue("@BirthDay", m_dtBirthDay.Value);
            komut.Parameters.AddWithValue("@Phone", m_txtPhone.Text);
            komut.Parameters.AddWithValue("@Adress", m_txtAdres.Text);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.Parameters.AddWithValue("@CityId", m_comCity.SelectedValue);
            komut.Parameters.AddWithValue("@DistrictId", m_comDistrict.SelectedValue);
            komut.Parameters.AddWithValue("@id", Convert.ToInt32(m_txtPatienId.Text));

            komut.ExecuteNonQuery();
            Baglanti.Close();

            MessageBox.Show("Bilgiler başarıyla güncellendi.");
        }

        private void Kaydet_bttn_Click(object sender, EventArgs e)
        {
            #region Validasyon Kontrolleri
            //Validasyon: Ad, Soyad ve Telefon alanlarının boş olup olmadığını kontrol ediyoruz. Eğer herhangi biri boşsa, kullanıcıya uyarı veriyoruz ve işlemi durduruyoruz.
            if (string.IsNullOrWhiteSpace(m_txtName.Text) || string.IsNullOrWhiteSpace(m_txtSurname.Text) || string.IsNullOrWhiteSpace(m_txtPhone.Text))
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz!");
                return;
            }

            if (m_comCity.SelectedIndex == -1 || m_comDistrict.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen geçerli bir şehir ve ilçe seçiniz!");
                return;
            }

            if (m_dtBirthDay.Value > DateTime.Now)
            {
                MessageBox.Show("Doğum tarihi bugünden büyük olamaz!");
                return;
            }

            if (m_txtPhone.Text.Length < 10 || m_txtPhone.Text.Length > 12)
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz!");
                return;
            }

            if (!m_txtPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!");
                return;
            }

            if (m_txtName.Text.Length > 50 || m_txtSurname.Text.Length > 50)
            {
                MessageBox.Show("Ad ve soyad 50 karakteri geçemez!");
                return;
            }
            #endregion

            if (Convert.ToInt32(m_txtPatienId.Text) > 0)
            {
                Update();
            }
            else
            {
                Save();
            }
            Clean();

        }

        private void m_comCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (m_comCity.SelectedValue == null || m_comCity.SelectedValue is DataRowView)
                return;

            int secilenSehirId;
            int cityId = Convert.ToInt32(m_comCity.SelectedValue);

            IlceleriGetir(cityId);
        }

        private void frmPatien_Load(object sender, EventArgs e)
        {
            m_txtName.Focus();
            m_txtName.Select();
            CitySelect();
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

            VerileriGoster(m_txtSearchName.Text, m_txtSearchSurname.Text, BaslangicTarihi, BitisTarihi);
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = null;
        }

        private void m_comCity_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (m_comCity.SelectedValue == null || m_comCity.SelectedValue is DataRowView)
                return;

            int secilenSehirId;
            int cityId = Convert.ToInt32(m_comCity.SelectedValue);

            IlceleriGetir(cityId);
        }


        private void bttn_Sil_Click(object sender, EventArgs e)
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
                    if (Baglanti.State == ConnectionState.Open) Baglanti.Close();
                }
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void bttn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenPatienId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);

                // DataReader yerine DataTable kullanarak veriyi hafızaya alıyoruz
                DataTable dtHasta = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("Select * from Patien where PatienId = @id", Baglanti);
                da.SelectCommand.Parameters.AddWithValue("@id", secilenPatienId);

                da.Fill(dtHasta); // Bağlantı burada açılır, veriyi çeker ve hemen kapanır!

                if (dtHasta.Rows.Count > 0)
                {
                    DataRow satir = dtHasta.Rows[0]; // İlk satırı alıyoruz

                    m_txtPatienId.Text = satir["PatienId"].ToString();
                    m_txtName.Text = satir["Name"].ToString();
                    m_txtSurname.Text = satir["Surname"].ToString();
                    m_txtPhone.Text = satir["Phone"].ToString();
                    m_txtAdres.Text = satir["Adress"].ToString();
                    m_dtBirthDay.Value = Convert.ToDateTime(satir["BirthDay"]);
                    if (satir["CityId"] != DBNull.Value)
                    {
                        m_comCity.SelectedValue = satir["CityId"];
                    }
                    if (satir["DistrictId"] != DBNull.Value)
                    {
                        m_comDistrict.SelectedValue = satir["DistrictId"];
                    }
                    MessageBox.Show("Hasta bilgileri başarıyla getirildi.");
                }
            }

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

        private void bttnAddService_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen önce listeden bir Hasta seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }
            int SecilenHastaId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.SecilenPatienId = SecilenHastaId;
            frmServiceEdit.ShowDialog();
        }
    }
}
