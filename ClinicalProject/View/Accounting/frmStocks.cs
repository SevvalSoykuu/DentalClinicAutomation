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
    public partial class frmStocks : Form
    {
        public frmStocks()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void verileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(@" Select STC.StockId AS 'StockId'
           ,STC.ProductCode AS 'Ürün Kodu'
           ,STC.StockName AS 'Stok Adı'
           ,ST.TypeName As 'Çeşit'
           ,STC.Count AS 'Miktar'
           ,STC.Unit AS 'Birim'
           ,STC.PurchasePrice AS 'Alış Fiyatı'
           ,(STC.Count * STC.PurchasePrice)  As 'Toplam Alış Fiyatı'
           ,STC.Description AS 'Açıklama'
           ,STC.MinimumStockCount AS 'Minimum Stok Miktarı'
           ,STC.InsertDateTime AS 'Kayıt Tarihi'
           ,STC.UpdateDateTime AS 'Güncelleme Tarihi'
           from Stock AS STC
           LEFT JOIN StockType AS ST ON  STC.StockTypeId = ST.StockTypeId
           where (@CheckDeleted = 1 AND STC.Status = 0)
           OR (@CheckActive = 1 AND STC.Status = 1)
           OR (@CheckDeleted = 0 AND @CheckActive = 0 AND STC.Status=1)
           Order By STC.StockId DESC
           ", Connection);

            da.SelectCommand.Parameters.AddWithValue("@CheckDeleted", m_checkDeleted.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@CheckActive", m_checkActive.Checked ? 1 : 0);

            DataTable dt = new DataTable();
            da.Fill(dt);
            Connection.Close();
            Decimal toplamAlisFiyati = 0;
            int toplamKayit = dt.Rows.Count;
            foreach (DataRow Row in dt.Rows)
            {
                if (Row["Toplam Alış Fiyatı"]!= DBNull.Value)
                {
                    toplamAlisFiyati += Convert.ToDecimal(Row["Toplam Alış Fiyatı"]);
                }
            }
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Çeşit"] = $"Kayıt Sayısı: {toplamKayit}";
            toplamSatir["Toplam Alış Fiyatı"] = toplamAlisFiyati;
            dt.Rows.Add(toplamSatir);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["StockId"].Visible = false;
        }
        private void frmStocks_Load(object sender, EventArgs e)
        {
            verileriGoster();
        }
        private void m_checkAktive_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkActive.Checked)
            {
                m_checkDeleted.Checked = false;
            }
            verileriGoster();
            pb_Delete.Visible = true;
        }

        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkDeleted.Checked)
            {
                m_checkActive.Checked = false;
            }
            verileriGoster();
            pb_Delete.Visible = false;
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
        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden bir Stok seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int SelectedStockId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StockId"].Value);
            frm_AddStock frm_AddStock = new frm_AddStock();
            frm_AddStock.StockId = SelectedStockId;

            frm_AddStock.ShowDialog();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void StockAra(String StockName)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select STC.StockId AS 'StockId'
 ,ST.TypeName As 'Çeşit'
 ,STC.StockName AS 'Stok Adı'
 ,STC.Count AS 'Miktar'
 ,STC.Unit AS 'Birim'
 ,STC.Description AS 'Açıklama'
 ,STC.PurchasePrice AS 'Alış Fiyatı'
 ,STC.ProductCode AS 'Ürün Kodu'
 ,STC.Status AS 'Aktiflik'
 ,STC.MinimumStockCount AS 'Minimum Stok Miktarı'
 from Stock AS STC
 LEFT JOIN StockType AS ST ON  STC.StockTypeId = ST.StockTypeId
 where (@CheckDeleted = 1 AND STC.Status = 0)
           OR (@CheckActive = 1 AND STC.Status = 1)
           OR (@CheckDeleted = 0 AND @CheckActive = 0 AND STC.Status=1)
AND (@StockName = '' OR STC.StockName LIKE @StockName)
Order By STC.StockId DESC", Connection);

            da.SelectCommand.Parameters.AddWithValue("@StockName", "%" + StockName + "%");

            da.SelectCommand.Parameters.AddWithValue("@CheckDeleted", m_checkDeleted.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@CheckActive", m_checkActive.Checked ? 1 : 0);

            DataTable dt = new DataTable();
            da.Fill(dt);
            Connection.Close();
            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Çeşit"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Connection.Close();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            StockAra(txt_StockNameSearch.Text);
        }
        private void Delete(int StockId)
        {
            Connection.Open();
            SqlCommand komut = new SqlCommand("Update Stock Set Status =0 where StockId =@StockId", Connection);
            komut.Parameters.AddWithValue("@StockId", StockId);
            komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void pb_Delete_Click(object sender, EventArgs e)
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
            Delete(id);
            verileriGoster();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            if (row.Cells["Miktar"].Value == null || row.Cells["Minimum Stok Miktarı"].Value == null)
                return;

            if (row.Cells["Miktar"].Value != DBNull.Value && row.Cells["Minimum Stok Miktarı"].Value != DBNull.Value)
            {
                decimal stokMiktari = Convert.ToDecimal(row.Cells["Miktar"].Value);
                decimal minimumStok = Convert.ToDecimal(row.Cells["Minimum Stok Miktarı"].Value);

                if (stokMiktari < minimumStok)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void bttn_Listele_Click(object sender, EventArgs e)
        {
            verileriGoster();
        }
    }
}
