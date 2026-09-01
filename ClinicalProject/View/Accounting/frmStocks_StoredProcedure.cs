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

namespace ClinicalProject.View.Accounting
{
    public partial class frmStocks_StoredProcedure : Form
    {
        public frmStocks_StoredProcedure()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetList(string stockName, bool checkDeleted)
        {
            SqlCommand cmd = new SqlCommand("sp_StockList",Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", !checkDeleted);
            cmd.Parameters.AddWithValue("@StockName",stockName);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            da.Fill(dt);
            Connection.Close();
            dataGridView1.DataSource = dt;
            Decimal toplamAlisFiyati = 0;
            int toplamKayit = dt.Rows.Count;

            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Stok tipi"] = $"Kayıt Sayısı: {toplamKayit}";
            toplamSatir["TotalPurchasePrice"] = toplamAlisFiyati;
            dt.Rows.Add(toplamSatir);
           
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
        }
        private void Clean()
        {
            txt_StockNameSearch.Text = "";
            txt_StockNameSearch.Focus();
        }
        private void Delete(int StockId)
        {
            SqlCommand cmd = new SqlCommand("sp_StockDelete", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StockId",StockId);
            cmd.Parameters.AddWithValue("@Status" ,false);
           
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            cmd.ExecuteNonQuery();
            Connection.Close();

            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //Connection.Open();
            //SqlCommand komut = new SqlCommand("Update Stock Set Status =0 where StockId =@StockId", Connection);
            //komut.Parameters.AddWithValue("@StockId", StockId);
            //komut.ExecuteNonQuery();
            //Connection.Close();
            //MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void FrmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void frmStocks_StoredProcedure_Load(object sender, EventArgs e)
        {
           
            GetList(txt_StockNameSearch.Text, check_Deleted.Checked);
            try
            {
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.Columns["StockId"].HeaderText = "Stok No";
                dataGridView1.Columns["ProductCode"].HeaderText = "Stok Kodu";
                dataGridView1.Columns["TotalPurchasePrice"].HeaderText = "Toplam Alış Fiyatı";

            }
            catch
            {

            }
            //datagridcolumnayarla();
            dataGridView1.ReadOnly = true;

           // dataGridView1.Columns["StockId"].Visible = false;
         

            this.KeyPreview = true;
            this.KeyDown += FrmExitToKeyDown;
        }
        public void datagridcolumnayarla()
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[2].Value.ToString().Trim() != "")
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader; // boyut ayarlama
            }
            else
            {
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // boyut ayarlama
            }
        }
        private void btn_Search_Click(object sender, EventArgs e)
        {
            GetList(txt_StockNameSearch.Text, check_Deleted.Checked);
        }
        private void btn_List_Click_1(object sender, EventArgs e)
        {
            GetList(txt_StockNameSearch.Text, check_Deleted.Checked);
        }
        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            GetList(txt_StockNameSearch.Text, check_Deleted.Checked);
            if (check_Deleted.Checked)
            {
                btn_Delete.Visible = false;
            }
            else
            {
                btn_Delete.Visible = true;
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
                var worksheet = WorkBook.Worksheets.Add("Stock");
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
                saveDialog.FileName = $"Stock_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";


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

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz Stoğu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var idValue = dataGridView1.SelectedRows[0].Cells["StockId"].Value;
            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("Geçerli bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(idValue);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz gideri seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu kaydı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (secim == DialogResult.Yes)
            {
                Delete(id);
                GetList(txt_StockNameSearch.Text, check_Deleted.Checked);
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void bttn_Update_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
