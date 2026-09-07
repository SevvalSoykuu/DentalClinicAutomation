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
        public int SecilenId { get; private set; }   // get herkese açık → PatienFile2 bunu okuyabilir.//set private → sadece frmHastaDosyalari'nin kendi içinden değiştirilebilir, dışarıdan biri yanlışlıkla değiştiremez.
        public frmPatienFileList()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetFilterList(string Name, string Surname, DateTime StartDate, DateTime EndDate)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_PatienFileByColumn",Connection);
            cmd.CommandType=CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", check_Deleted.Checked ? 0 : 1);
            cmd.Parameters.AddWithValue("@Name", "%" + Name + "%");
            cmd.Parameters.AddWithValue("@Surname", "%" + Surname + "%");
            cmd.Parameters.AddWithValue("@DateFilterActive", check_DateFilter.Checked ? 1 : 0);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void frmPatienFileList_Load(object sender, EventArgs e)
        {
            DateTime BaslangicTarihi = DateTime.Now;
            DateTime BitisTarihi = DateTime.Today.AddDays(1).AddSeconds(-1);
            string name = txt_SearchName.Text;
            string surname = txt_SearchSurname.Text;
            GetFilterList(name, surname, BaslangicTarihi, BitisTarihi);
            GetColumns();
            btn_Exit.Visible = false;
            this.KeyPreview = true;
            this.KeyDown += frmExitToKeyDown;
        }

        private void GetColumns()
        {
            dataGridView1.Columns["PatienFileId"].HeaderText ="Dosya Numarası";
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.Columns["PatienName"].HeaderText = "Hasta Adı";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";

        }

        private void frmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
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
                btn_EditPatienFile_Click(sender, e);
        }
        private void checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Deleted.Checked)
            {
                btn_EditPatienFile.Visible = false;
            }
            else { btn_EditPatienFile.Visible = true; }
                GetFilterList();
        }
        private void btn_ExceldeAc_Click(object sender, EventArgs e)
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
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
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
            GetFilterList(Name, Surname, BaslangicTarihi, BitisTarihi);
        }
        private void btn_EditPatienFile_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kayıt seçin.");
                return;
            }
            int patienFileId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatienFileId"].Value);
            int patienId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatienId"].Value);
            frmPatienFile frm = new frmPatienFile();
            frm.PatienId = patienId;
            frm.PatienFileId = patienFileId;
            frm.ShowDialog();
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = "";
            check_DateFilter.Checked = false;
            check_Deleted.Checked = false;
            GetFilterList();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
        }
    }
}
