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
using ClosedXML.Excel;
using System.IO;
using DevExpress.Utils;
namespace ClinicalProject.View
{
    public partial class frmTracking : Form
    {
        public frmTracking()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void VerileriGoster(bool checkDateFilter,DateTime StartTime, DateTime EndTime)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand cmd = new SqlCommand("sel_DailyTrackingByColumn",Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@checkDateFilter", checkDateFilter );
            cmd.Parameters.AddWithValue("@StartDate", new DateTime(StartTime.Year, StartTime.Month, StartTime.Day, 00, 00, 00));
            cmd.Parameters.AddWithValue("@EndDate", new DateTime(EndTime.Year, EndTime.Month, EndTime.Day, 23, 59, 59));
            //Da.SelectCommand.Parameters.AddWithValue("@checkDateFilter", check_DateFilter.Checked ? 1 : 0);
            //Da.SelectCommand.Parameters.AddWithValue("@StartTime", new DateTime(StartTime.Year, StartTime.Month, StartTime.Day, 00, 00, 00));
            //Da.SelectCommand.Parameters.AddWithValue("@EndTime", new DateTime(EndTime.Year, EndTime.Month, EndTime.Day, 23, 59, 59));

            DataTable dt = new DataTable();
            Da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();

            dt.Columns.Add("Çalışma Süresi", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                if (row["TotalMinutes"] == DBNull.Value)
                {
                    row["Çalışma Süresi"] = "";
                    continue;
                }
                int dakika = Convert.ToInt32(row["TotalMinutes"]);
                TimeSpan sure = TimeSpan.FromMinutes(dakika);
                row["Çalışma Süresi"] = $"{(int)sure.TotalHours} saat{sure.Minutes} dk";
            }

            int toplamDakika = 0;
            decimal toplamTutar = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["TotalMinutes"] != DBNull.Value)
                    toplamDakika += Convert.ToInt32(row["TotalMinutes"]);

                if (row["Amount"] != DBNull.Value)
                    toplamTutar += Convert.ToDecimal(row["Amount"]);
            }
            TimeSpan toplamSure = TimeSpan.FromMinutes(toplamDakika);
            string toplamSureText = $"{(int)toplamSure.TotalHours} sa {toplamSure.Minutes} dk";

            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Description"] = $"Kayıt Sayısı: {toplamKayit}";
            toplamSatir["Çalışma Süresi"] = toplamSureText;
            toplamSatir["Amount"] = toplamTutar;
            dt.Rows.Add(toplamSatir);

            dataGridView1.DataSource = dt;
        }

        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            cmb_FinishHour.SelectedIndex = -1;
            cmb_startHour.SelectedIndex = -1;
            txt_Description.Clear();

            cmb_FinishHour.SelectedIndex = -1;
            dataGridView1.DataSource = null;
        }
        private void Save()
        {
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date;

            TimeSpan BaslangicSaat = cmb_startHour.Text != null
                ? TimeSpan.Parse(cmb_startHour.Text.ToString())
                : TimeSpan.Zero;

            TimeSpan BitisSaati = cmb_FinishHour.Text != null
                ? TimeSpan.Parse(cmb_FinishHour.Text.ToString())
                : TimeSpan.Zero;

            DateTime Baslangic = BaslangicTarihi.Add(BaslangicSaat);
            DateTime Bitis = BitisTarihi.Add(BitisSaati);

            if (Baslangic > Bitis)
            {
                MessageBox.Show("Başlangıç tarihi/saati, bitiş tarihinden büyük olamaz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_Description.Text))
            {
                MessageBox.Show("Açıklama alanı boş olamaz.");
                return;
            }

            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand(@"
            Insert into DailyTracking (StartDateTime, EndDateTime, Description)
            values (@StartDateTime, @EndDateTime, @Description)", Connection);

            komut.Parameters.AddWithValue("@StartDateTime", Baslangic);
            komut.Parameters.AddWithValue("@EndDateTime", Bitis);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text.Trim());
            komut.ExecuteNonQuery();
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clean();
        }
        private void Sil(int DailyTrackingId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand(@"Update DailyTracking set Status =0 Where DailyTrackingId = @DailyTrackingId", Connection);
            komut.Parameters.AddWithValue("@DailyTrackingId", DailyTrackingId);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                var worksheet = WorkBook.Worksheets.Add("Tracking");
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
                saveDialog.FileName = $"Tracking_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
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
        private void frmTracking_Load(object sender, EventArgs e)
        {
            GetFilterList();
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
        private void GetFilterList()
        {
            bool checkDateFilter = check_DateFilter.Checked;
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date;
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz!");
                return;
            }
            VerileriGoster(checkDateFilter,BaslangicTarihi, BitisTarihi);
            GetColumns();
        }

        private void GetColumns()
        {
           dataGridView1.Columns["DailyTrackingId"].Visible = false;
           dataGridView1.Columns["Description"].HeaderText = "Açıklama";
           dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
           dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
           dataGridView1.Columns["StartDateTime"].HeaderText = "Başlangıç Saati";
           dataGridView1.Columns["EndDateTime"].HeaderText = "Bitiş Saaati";
           dataGridView1.Columns["TotalMinutes"].HeaderText = "Toplam Süre";
           dataGridView1.Columns["Amount"].HeaderText = "Tutar";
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
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["Description"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir kayıt seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz kolonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id;
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["DailyTrackingId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz kolonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu kolonu silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (secim == DialogResult.Yes)
            {
                Sil(id);
                GetFilterList();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            Save();
        }
    }
}
