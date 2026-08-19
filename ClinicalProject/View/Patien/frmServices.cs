using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Diagrams;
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

namespace ClinicalProject.View.Patien
{
    public partial class frmServices : Form
    {
        public frmServices()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void verileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select Sr.ServiceId As 'id'
 ,St.TypeName As 'Hizmet Tipi'
 ,Sr.Description As 'Açıklama'
 ,Sr.Fee As 'Ücret'
 ,Sr.InsertDateTime As 'Kayıt Tarihi'
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
 from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.ServiceTypeId = St.ServiceTypeId
 Where Sr.Status =@Status
 Order By Sr.InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status", checkDeleted.Checked ? 0 : 1);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();

            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }
        private void frmServices_Load(object sender, EventArgs e)
        {
            verileriGoster();
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (checkDeleted.Checked)
            {
                pb_Delete.Visible = false;
                btn_Duzenle.Visible = false;
            }
            else
            {
                pb_Delete.Visible = true;
                btn_Duzenle.Visible = true;
            }
            verileriGoster();
        }
        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen önce listeden bir Hizmet seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }
            int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.SecilenId = SecilenId;
            frmServiceEdit.ShowDialog();

        }

        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services Set Status=0 WHERE ServiceId=@ServiceId", Connection);
            komut.Parameters.AddWithValue("@ServiceId", id);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void bttn_Listele_Click(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void pb_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz Hizmeti seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }
            var idValue = dataGridView1.SelectedRows[0].Cells["id"].Value;
            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("Geçerli bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(idValue);
            Delete(id);
            verileriGoster();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            verileriGoster();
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
                var worksheet = WorkBook.Worksheets.Add("Services");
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
                saveDialog.FileName = $"Sercives_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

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

        private void bttnAddService_Click(object sender, EventArgs e)
        {
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.ShowDialog();
        }

        private void bttnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
