using ClosedXML.Excel;
using DevExpress.XtraEditors.Controls;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Wordprocessing;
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

        private void GetList(bool checkDeleted, bool checkTypes,int selectedTypeId)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd=new SqlCommand("sel_ServicesByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@checkDeleted", checkDeleted);
            cmd.Parameters.AddWithValue("@checkServiceType", checkTypes);
            cmd.Parameters.AddWithValue("@ServiceTypeId", selectedTypeId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void GetFilterList()
        {
            bool checkDeleted = check_Deleted.Checked;
            bool checkTypes = check_EmpTypes.Checked;
            int selectedTypeId = Convert.ToInt32(cmb_EmployeeTypes.SelectedValue);
            GetList(checkDeleted, checkTypes, selectedTypeId);
            GetColumns();
        }

        private void GetColumns()
        {
            dataGridView1.Columns["ServiceId"].Visible = false;
            dataGridView1.Columns["TypeName"].HeaderText = "Hizmet Tipi";
            dataGridView1.Columns["Description"].HeaderText = "Açıklama";
            dataGridView1.Columns["Fee"].HeaderText = "Fiyat";
            dataGridView1.Columns["UpdateDateTime"].HeaderText="Güncelleme Tarihi";
            dataGridView1.Columns["InsertDateTime"].HeaderText="Kayıt Tarihi";
        }

        private void frmServices_Load(object sender, EventArgs e)
        {
            GetFilterList();
            GetServiceTypes();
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
        private void GetServiceTypes()
        {
            Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"SELECT TypeName,ServiceTypeId FROM ServiceTypes where Status=1 Order By TypeName",Connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmb_EmployeeTypes.DataSource = null;
            cmb_EmployeeTypes.DataSource = dt.Copy();
            cmb_EmployeeTypes.DisplayMember= "TypeName";
            cmb_EmployeeTypes.ValueMember = "ServiceTypeId";
            cmb_EmployeeTypes.SelectedIndex = -1;

            Connection.Close();
        }
        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services Set Status=0 WHERE ServiceId=@ServiceId", Connection);
            komut.Parameters.AddWithValue("@ServiceId", id);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Deleted.Checked)
            {
                btn_Delete.Visible = false;
                btn_Duzenle.Visible = false;
            }
            else
            {
                btn_Delete.Visible = true;
                btn_Duzenle.Visible = true;
            }
            GetFilterList();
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
        private void btn_AddService_Click(object sender, EventArgs e)
        {
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.ShowDialog();
        }

        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen önce listeden bir Hizmet seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }
            int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ServiceId"].Value);
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.SecilenId = SecilenId;
            frmServiceEdit.ShowDialog();
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz Hizmeti seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }
            var idValue = dataGridView1.SelectedRows[0].Cells["ServiceId"].Value;
            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show("Geçerli bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(idValue);
            if (id == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz kaydı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                GetFilterList();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Clean()
        {
            cmb_EmployeeTypes.SelectedIndex = -1;
        }

        private void check_EmpTypes_CheckedChanged(object sender, EventArgs e)
        {
            if (!check_EmpTypes.Checked) { cmb_EmployeeTypes.Visible = false; lbl_EmpTypes.Visible = false; }
            else { cmb_EmployeeTypes.Visible = true; lbl_EmpTypes.Visible = true; }
        }
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
        }

       
    }
}
