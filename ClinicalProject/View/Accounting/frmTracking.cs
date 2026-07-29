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
namespace ClinicalProject.View
{
    public partial class frmTracking : Form
    {
        public frmTracking()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
     
        private void VerileriGoster(DateTime StartTime,DateTime EndTime)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlDataAdapter Da = new SqlDataAdapter(@"Select DT.DailyTrackingId AS 'Id' 
,DT.Description As 'Açıklama',
DT.InsertDateTime As 'Kayıt Tarihi' ,
DT.StartDateTime As 'Başlama Saati',
DT.EndDateTime AS 'Bitiş Saati'
from DailyTracking As DT
where DT.Status = 1 
AND(@checkDateFilter=0 OR DT.StartDateTime >= @StartTime and DT.EndDateTime<= @EndTime),
Order by DT.DailyTrackingId desc
", Connection);
            Da.SelectCommand.Parameters.AddWithValue("@checkDateFilter", m_checkDateFilter.Checked ? 1 : 0);
            Da.SelectCommand.Parameters.AddWithValue("@StartTime",StartTime);
            Da.SelectCommand.Parameters.AddWithValue("@EndTime",EndTime);

            DataTable dt = new DataTable();
            Da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["Id"].FillWeight = 40;
            dataGridView1.Columns["Açıklama"].FillWeight = 150;
            dataGridView1.Columns["Kayıt Tarihi"].FillWeight = 90;
            dataGridView1.Columns["Başlama Saati"].FillWeight = 70;
            dataGridView1.Columns["Bitiş Saati"].FillWeight = 70;

            Connection.Close();

            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Açıklama"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            if (cmb_startHour.SelectedItem == null)
            {
                MessageBox.Show("Lütfen başlangıç saatini seçin.");
                return;
            }
            if (cmb_FinishHour.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bitiş saatini seçin.");
                return;
            }
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date;
            TimeSpan BaslangicSaat = cmb_startHour.SelectedItem != null ? TimeSpan.Parse(cmb_startHour.SelectedItem.ToString()) : TimeSpan.Zero;
            TimeSpan BitisSaati = cmb_FinishHour.SelectedItem != null ? TimeSpan.Parse(cmb_FinishHour.SelectedItem.ToString()) : TimeSpan.Zero;

            DateTime Baslangic = BaslangicTarihi.Add(BaslangicSaat);
            DateTime Bitis = BitisTarihi.Add(BitisSaati);

            if (Baslangic > Bitis)
            {
                MessageBox.Show("Başlangıç tarihi/saati, bitiş tarihinden büyük olamaz.");
                return;
            }
            VerileriGoster(Baslangic,Bitis);
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            cmb_FinishHour.SelectedIndex = -1;
            cmb_startHour.SelectedIndex = -1;
            txt_Description.Clear();
        }
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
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
            MessageBox.Show("Kayıt başarıyla eklendi.");
            Clean();
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void Sil(int DailyTrackingId)
        {
            if(Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand komut = new SqlCommand(@"Update DailyTracking set Status =0 Where DailyTrackingId = @DailyTrackingId", Connection);
            komut.Parameters.AddWithValue("@DailyTrackingId",DailyTrackingId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void bttn_Sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["Açıklama"].Value == DBNull.Value)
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
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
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
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
    }
}
