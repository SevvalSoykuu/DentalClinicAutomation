using ClinicalProject.View.Accounting;
using ClosedXML.Excel;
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
    public partial class frmExpenses : Form
    {
        public frmExpenses()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        private void GetList(DateTime BaslangicTarihi, DateTime BitisTarihi,bool checkDateFilter)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand cmd = new SqlCommand("sel_ExpensesByColumn",Connection);
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StartTime", BaslangicTarihi);
            cmd.Parameters.AddWithValue("@EndTime", BitisTarihi);
            cmd.Parameters.AddWithValue("@DateTimeFilter", checkDateFilter);
            DataTable dt = new DataTable();
            Da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();

            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["CategoryName"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            dataGridView1.DataSource = dt;
            dataGridView1.AutoGenerateColumns = true;
            
            dataGridView1.AllowUserToAddRows = false;
        }
        private void GetFilterList()
        {
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            GetList(BaslangicTarihi, BitisTarihi, check_DateFilter.Checked);
            GetColumns();
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txt_Description.Clear();
            nupd_Tutar.Value = 0;
            txt_ExpenseId.Text = "0";
            cmb_Category.SelectedIndex = -1;
            dataGridView1.DataSource = null;
        }
        private void GetCategory()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            
            SqlCommand cmd = new SqlCommand("sel_ExpenseCategoryByColumn",Connection);
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            Da.Fill(dt);
            cmb_Category.DataSource = null;
            cmb_Category.DataSource = dt;
            cmb_Category.DisplayMember = "CategoryName";
            cmb_Category.ValueMember = "ExpenseCategoryId";
            cmb_Category.SelectedIndex = -1;
            Connection.Close();
        }
        private void frmExpenses_Load(object sender, EventArgs e)
        {
            GetCategory();
            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }
        private void GetColumns()
        {
            dataGridView1.Columns["ExpenseId"].Visible = false;
            dataGridView1.Columns["CategoryName"].HeaderText = "Gider Tipi";
            dataGridView1.Columns["Description"].HeaderText = "Açıklama";
            dataGridView1.Columns["Amount"].HeaderText = "Tutar";
            dataGridView1.Columns["PaymentDate"].HeaderText = "Gider Tarihi";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Oluşturulma Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }
        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void Save()
        {
            if (cmb_Category.SelectedValue == null || cmb_Category.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir kategori seçin.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Description.Text))
            {
                MessageBox.Show("Açıklama alanı boş olamaz.");
                return;
            }
            if (nupd_Tutar.Value <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir tutar girin.");
                return;
            }
            if (Connection.State == ConnectionState.Closed)  Connection.Open();
          
            int kategoriId = Convert.ToInt32(cmb_Category.SelectedValue);
            decimal tutar = nupd_Tutar.Value;

            SqlCommand cmd = new SqlCommand("insert_Expenses", Connection);
            SqlDataAdapter da= new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ExpenseCategoryId", kategoriId);
            cmd.Parameters.AddWithValue("@PaymentDate", Convert.ToDateTime(dtp_PaymentDate.Value));
            cmd.Parameters.AddWithValue("@Amount", tutar);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text.Trim());
            cmd.ExecuteNonQuery();
            if (Connection.State == ConnectionState.Open)  Connection.Close();
            
            MessageBox.Show("Kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Clean();
        }
        private void Delete(int ExpenseId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand Komut = new SqlCommand(@"Update Expenses Set Status =0 where ExpenseId =@ExpenseId", Connection);
            Komut.Parameters.AddWithValue("@ExpenseId", ExpenseId);
            Komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void Update()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            
            SqlCommand cmd = new SqlCommand("upt_Expenses", Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ExpenseCategoryId", Convert.ToInt32(cmb_Category.SelectedValue));
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text.Trim());
            cmd.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            cmd.Parameters.AddWithValue("@PaymentDate", Convert.ToDateTime(dtp_PaymentDate.Value));
            cmd.Parameters.AddWithValue("@ExpenseId", Convert.ToInt32(txt_ExpenseId.Text));
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);

            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                var worksheet = WorkBook.Worksheets.Add("Expenses");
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
                saveDialog.Filter = "Excel Dosyası|*.xlsx";
                saveDialog.FileName = $"Expenses_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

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
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txt_ExpenseId.Text) > 0)
            {
                Update();
            }
            else
            {
                Save();
            }
            Clean();
            GetFilterList();
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells["CategoryName"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenExpenseId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ExpenseId"].Value);
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("sel_ExpensesById",Connection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ExpenseId", secilenExpenseId);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_ExpenseId.Text = satir["ExpenseId"].ToString();
                    txt_Description.Text = satir["Description"].ToString();
                    nupd_Tutar.Value = Convert.ToDecimal(satir["Amount"]);
                    //cmb_Category.SelectedValue = Convert.ToInt32(satir["CategoryId"]);
                    if (satir["ExpenseCategoryId"] != DBNull.Value)
                    {
                        cmb_Category.SelectedValue = Convert.ToInt32(satir["ExpenseCategoryId"]);
                    }
                }
                MessageBox.Show("Stok bilgileri düzenleme için yüklendi. Lütfen gerekli değişiklikleri yapın ve kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["CategoryName"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir Gider seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz veriyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id;
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ExpenseId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz gideri seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu gideri silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (secim == DialogResult.Yes)
            {
                Delete(id);
                GetFilterList();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
