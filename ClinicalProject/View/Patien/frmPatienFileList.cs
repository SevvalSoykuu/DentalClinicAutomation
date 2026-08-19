using ClosedXML.Excel;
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
using System.Windows.Forms.VisualStyles;

namespace ClinicalProject.View.Patien
{
    public partial class frmPatienFileList : Form
    {
        public bool SecimModu { get; set; } = false;
        public int SecilenId { get; private set; }   // get herkese açık → PatienFile2 bunu okuyabilir.//set private → sadece frmHastaDosyalari'nin kendi içinden değiştirilebilir, dışarıdan biri yanlışlıkla değiştiremez.
        public frmPatienFileList()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void HastalariGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select
  PatienId As 'id'
,Name + ' ' + Surname As'Hasta Adı'
,Phone As 'Telefon'
,Adress As 'Adres'
  From Patien  
  Where Status =@Status
AND (@name = '' OR Name Like @name)
AND (@Surname='' OR Surname Like @Surname)
AND (@DateFilterActive =0 OR InsertDateTime BETWEEN @StartTime AND @EndTime)
  Order By InsertDateTime desc", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", check_Deleted.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@name", "%" + txt_SearchName.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@Surname", "%" + txt_SearchSurname.Text + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", check_DateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartTime", dtp_BeginTime.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("@EndTime", dtp_EndTime.Value.Date);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void VerileriGoster(string Name, string surname, DateTime BaslangicTarihi, DateTime BitisTarihi)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select
 PF.PatienFileId
  ,Pt.PatienId
  ,Pt.Name + Pt.Surname As 'Hasta Adı'
  ,PF.InsertDateTime As 'Kayıt Tarihi'
  ,PF.UpdateDateTime As 'Güncelleme Tarihi' 
  From PatienFile As PF 
  LEFT JOIN Patien AS Pt ON PF.PatienId = Pt.PatienId 
  Where PF.Status =@Status
AND (@name = '' OR Pt.Name Like @name)
AND (@Surname='' OR Pt.Surname Like @Surname)
AND (@DateFilterActive =0 OR PF.InsertDateTime BETWEEN @StartTime AND @EndTime)
  Order By PF.InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", check_Deleted.Checked ? 0 : 1);
            da.SelectCommand.Parameters.AddWithValue("@name", "%" + Name + "%");
            da.SelectCommand.Parameters.AddWithValue("@Surname", "%" + surname + "%");
            da.SelectCommand.Parameters.AddWithValue("@DateFilterActive", check_DateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@StartTime", BaslangicTarihi);
            da.SelectCommand.Parameters.AddWithValue("@EndTime", BitisTarihi);

        
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void frmPatienFileList_Load(object sender, EventArgs e)
        {
            if (SecimModu)
            {
                HastalariGoster();
                this.Text = "Hasta Seç";
                check_Deleted.Visible = false;
                btn_Exit.Visible = false;
                btn_ExceldeAc.Visible = false;
            }
            else if (!SecimModu)
            {

                DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
                DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
                if (BaslangicTarihi > BitisTarihi)
                {
                    MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                    return;
                }

                VerileriGoster(txt_SearchName.Text, txt_SearchSurname.Text, BaslangicTarihi, BitisTarihi);
               
                btn_Exit.Visible = false;
            }
        }
        private void m_checkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked)
            {
                dtp_BeginTime.Visible = true;
                dtp_EndTime.Visible = true;
                label13.Visible = true;
            }
            else
            {
                dtp_BeginTime.Visible = false;
                dtp_EndTime.Visible = false;
                label13.Visible = false;
            }
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btn_Duzenle_Click(sender, e);
        }
        private void checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (SecimModu)
            {
                HastalariGoster();
            }
            else
            {
                DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
                DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
                if (BaslangicTarihi > BitisTarihi)
                {
                    MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                    return;
                }
                VerileriGoster(txt_SearchName.Text, txt_SearchSurname.Text, BaslangicTarihi, BitisTarihi);
            }
        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            if (SecimModu) { HastalariGoster(); }

            else
            {
                DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
                DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
                if (BaslangicTarihi > BitisTarihi)
                {
                    MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                    return;
                }
                VerileriGoster(txt_SearchName.Text, txt_SearchSurname.Text, BaslangicTarihi, BitisTarihi);
            }
          
        }
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = "";
            check_DateFilter.Checked = false;
            check_Deleted.Checked = false;

            if (SecimModu) { HastalariGoster(); }

            else
            {
                DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
                DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
                if (BaslangicTarihi > BitisTarihi)
                {
                    MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                    return;
                }
                VerileriGoster(txt_SearchName.Text, txt_SearchSurname.Text, BaslangicTarihi, BitisTarihi);
            }
        }

        private void btn_ExceldeAc_Click(object sender, EventArgs e)
        {
            if (!SecimModu)
            {
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Excele aktarılacak veri bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var WorkBook = new XLWorkbook())
                {
                    var workSheet = WorkBook.Worksheets.Add("PatienFile");
                    for (int clmn = 0; clmn < dataGridView1.Columns.Count; clmn++)
                    {
                        workSheet.Cell(1, clmn + 1).Value = dataGridView1.Columns[clmn].HeaderText;
                        workSheet.Cell(1, clmn + 1).Style.Font.Bold = true;
                    }
                    for (int row = 0; row < dataGridView1.Rows.Count; row++)
                    {
                        if (dataGridView1.Rows[row].IsNewRow) continue;
                        for (int clmn = 0; clmn < dataGridView1.Columns.Count; clmn++)
                        {
                            var cellValue = dataGridView1.Rows[row].Cells[clmn].Value;
                            workSheet.Cell(row + 2, clmn + 1).Value = cellValue?.ToString() ?? "";
                        }
                    }
                    workSheet.Columns().AdjustToContents();
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "Excel Dosyası|*.xlcx";
                    saveDialog.FileName = $"PatienFile_{DateTime.Now:yyyMMdd.HHmm}.xlsx";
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
        }
        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kayıt seçin.");
                return;
            }
            int patienFileId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatienFileId"].Value);
            int patienId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatienId"].Value);

            //if (SecimModu)
            //{
            //    SecilenId = id;
            //    HastalariGoster();
            //    this.DialogResult = DialogResult.OK;
            //    this.Close();
            //}
            //else
            //{
            frmPatienFile frm = new frmPatienFile();
            frm.PatienId = patienId;
            frm.PatienFileId = patienFileId;
            frm.ShowDialog();
            //}
        }

        private void btn_HastaEkle_Click(object sender, EventArgs e)
        {
            frmPatien frmPatien = new frmPatien();
            frmPatien.ShowDialog();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
