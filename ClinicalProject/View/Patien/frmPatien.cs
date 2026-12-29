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
using Clinical.Orchestration;
using Clinical.Types.Contracts;


namespace ClinicalProject.View
{
    public partial class frmPatien : Form
    {
        public frmPatien()
        {
            InitializeComponent();
        }
        private PatienOrchestration _patienOrch = new PatienOrchestration();
        private CityOrchestration _cityOrch = new CityOrchestration();
        private DistrictOrchestration _districtOrch = new DistrictOrchestration();
        private void GetFilterList(PatienRequest filter)
        {
            List<PatienContract> list = _patienOrch.GetPatienList(filter);
            int TotalRecords = list.Count;
            PatienContract totalRow = new PatienContract();
            totalRow.Name = $"Kayıt Sayısı: {TotalRecords}";
            list.Add(totalRow);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.DataSource = list;
        }
        private PatienContract GetPatienFromForm()
        {
            PatienContract p = new PatienContract();
            p.PatienId = Convert.ToInt32(txt_PatienId.Text);
            p.Name = txt_Name.Text;
            p.Surname = txt_Surname.Text;
            p.Phone = txt_Phone.Text;
            p.BirthDay = dtp_BirthDay.Value.Date;
            p.Adress = txt_Adres.Text;
            if (cmb_City.SelectedValue is int)
            {
                p.CityId = (int)cmb_City.SelectedValue;
            }
            if (cmb_District.SelectedValue is int)
                p.DistrictId = (int)cmb_District.SelectedValue;
            return p;
        }
        void Save()
        {
            _patienOrch.Insert(GetPatienFromForm());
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
            cmb_District.DataSource = null;
            txt_PatienId.Text = "0";
            txt_Name.Focus();
            txt_Name.Select();
            chk_DateFilter.Checked = false;
        }
        void IlceleriGetir(int cityId)
        {
            List<DistrictContract> list = _districtOrch.GetActiveDistricts(cityId);
            cmb_District.DisplayMember = "DistrictName";
            cmb_District.ValueMember = "DistrictId";
            cmb_District.DataSource = list;
            cmb_District.SelectedIndex = -1;
        }
        private void CitySelect()
        {
            List<CityContract> list = _cityOrch.GetActiveCities();
            cmb_City.DisplayMember = "CityName";
            cmb_City.ValueMember = "CityId";
            cmb_City.DataSource = list;
            cmb_City.SelectedIndex = -1;
        }
        public void Update()
        {
            if (dataGridView1.SelectedRows.Count > 0 && Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value) == 0)
            {
                MessageBox.Show("Lütfen geçerli bir Hasta seçin."); return;
            }
            _patienOrch.Update(GetPatienFromForm());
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
            GetFilterList();
        }
        private void m_comCity_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (!(cmb_City.SelectedValue is int))  //
                return;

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
            if (dtp_BeginTime.Value.Date > dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1))
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }

            PatienRequest filter = new PatienRequest();
            filter.Name = txt_SearchName.Text;
            filter.Surname = txt_SearchSurname.Text;
            filter.CheckDateFilter = chk_DateFilter.Checked;
            filter.EndDate = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            filter.BeginDate = dtp_BeginTime.Value.Date;
            GetFilterList(filter);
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
            dataGridView1.Columns["CityName"].HeaderText = "Şehir";
            dataGridView1.Columns["DistrictName"].HeaderText = "İlçe";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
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
                if (secilenPatienId == 0)
                    return;
                PatienContract patien = _patienOrch.GetPatienById(secilenPatienId);
                if (patien != null)
                {
                    txt_PatienId.Text = patien.PatienId.ToString();
                    txt_Name.Text = patien.Name.ToString();
                    txt_Surname.Text = patien.Surname.ToString();
                    txt_Phone.Text = patien.Phone.ToString();
                    txt_Adres.Text = patien.Adress.ToString();
                    if (patien.BirthDay.HasValue)
                    {
                        dtp_BirthDay.Value = patien.BirthDay.Value;
                    }
                    if (patien.CityId.HasValue)
                    {
                        cmb_City.SelectedValue = patien.CityId.Value;
                    }
                    if (patien.DistrictId.HasValue)
                    {
                        cmb_District.SelectedValue = patien.DistrictId.Value;
                    }
                    MessageBox.Show("Hasta Bilgileri başarıyla getirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen geçerli bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    _patienOrch.Delete(id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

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
            if (txt_Phone.Text.Length < 12 || txt_Phone.Text.Length > 14)
            {
                MessageBox.Show("Lütfen geçerli bir telefon numarası giriniz!");
                return;
            }
            //if (!txt_Phone.Text.All(char.IsDigit))
            //{
            //    MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır!");
            //    return;
            //}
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
