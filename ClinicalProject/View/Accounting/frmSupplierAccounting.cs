using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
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
    public partial class frmSupplierAccounting : Form
    {
        public frmSupplierAccounting()
        {
            InitializeComponent();
        }
        public int SupplierId { get; set; }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True;Connect Timeout=30");
        private void LoadSupplierInfo()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_SupplierByColumn", Connection);
            cmd.Parameters.AddWithValue("@SupplierId", SupplierId);
            cmd.CommandType = CommandType.StoredProcedure;
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblSupplierName.Text = reader["Name"].ToString();
                }
            }
            Connection.Close();
        }
        private void frmSupplierAccounting_Load(object sender, EventArgs e)
        {
            txt_SupplierId.Text = SupplierId.ToString();
            LoadSupplierInfo();
            LoadPaymentTypes();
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
        private void GetList(DateTime BaslangicTarihi, DateTime BitisTarihi, bool checkDate, bool checkPaid, bool checkUnPaid)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_SupplierAccountingByColumn", Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@SupplierId", SupplierId);
            cmd.Parameters.AddWithValue("@checkDateFilter", checkDate);
            cmd.Parameters.AddWithValue("@StartTime", BaslangicTarihi);
            cmd.Parameters.AddWithValue("@EndTime", BitisTarihi);
            cmd.Parameters.AddWithValue("@chck_Paid", checkPaid);
            cmd.Parameters.AddWithValue("@chck_Unpaid", checkUnPaid);
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            Connection.Close();
        }
        private void LoadPaymentTypes()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_ExpenseCategoryByColumn", Connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@Status",1);
            da.Fill(dt);
            cmb_ProductType.DataSource = null;
            cmb_ProductType.DataSource = dt;
            cmb_ProductType.DisplayMember = "CategoryName";
            cmb_ProductType.ValueMember = "ExpenseCategoryId";
            cmb_ProductType.SelectedIndex = -1;
            Connection.Close();
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_SupplierAccounting", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ExpenseCategoryId", cmb_ProductType.SelectedValue);
            cmd.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            cmd.Parameters.AddWithValue("@IsPaid", check_IsPaid.Checked);
            cmd.Parameters.AddWithValue("@SupplierId", SupplierId);
            cmd.ExecuteNonQuery();
            Connection.Close();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_SupplierAccounting", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ExpenseCategoryId", cmb_ProductType.SelectedValue);
            cmd.Parameters.AddWithValue("@SupplierAccountingId", Convert.ToInt32(txt_SupplierAccountingId.Text));
            cmd.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            cmd.Parameters.AddWithValue("@IsPaid", check_IsPaid.Checked);
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
        }
        private void Clean()
        {
            check_IsPaid.Checked = false;
            check_Unpaid.Checked = false;
            check_DateFilter.Checked = false;   
            txt_SupplierAccountingId.Text = "";
            txt_Description.Text = "";
            cmb_ProductType.SelectedIndex = -1;
            nupd_Tutar.Value = 0;
            dtp_PaymentDate.Value = DateTime.Now;
            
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
                var worksheet = WorkBook.Worksheets.Add("SupplierAccounting");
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
                saveDialog.FileName = $"SupplierAccointing_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";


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
        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_SupplierAccounting", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SupplierAccountingId", id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void check_Paid_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Paid.Checked)
            {
                if (check_Unpaid.Checked)
                {
                    check_Unpaid.Checked = false;
                }  
            }
            GetFilterList();
        }
        private void check_Unpaid_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Unpaid.Checked)
            {
                if (check_Paid.Checked)
                {
                    check_Paid.Checked = false;
                }
            }
            GetFilterList();
        }
        private void check_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked)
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
        private void check_IsPaid_CheckedChanged(object sender, EventArgs e)
        {
            if (check_IsPaid.Checked)
            {
                dtp_PaymentDate.Enabled = true;
            }
            else
            {
                dtp_PaymentDate.Enabled = false;
            }
        }
        private void GetFilterList()
        {
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);
            bool checkDate = check_DateFilter.Checked;
            bool checkPaid = check_Paid.Checked;
            bool checkUnPaid = check_Unpaid.Checked;
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }
            GetList(BaslangicTarihi, BitisTarihi, checkDate, checkPaid, checkUnPaid);
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["SupplierAccountingId"].Visible = false;
            dataGridView1.Columns["Name"].HeaderText = "Tedarikçi Adı";
            dataGridView1.Columns["CategoryName"].HeaderText = "Gider Kategorisi";
            dataGridView1.Columns["Amount"].HeaderText = "Tutar";
            dataGridView1.Columns["Description"].HeaderText = "Açıklama";
            dataGridView1.Columns["PaymentDate"].HeaderText = "Ödeme Tarihi";
            dataGridView1.Columns["IsPaid"].Visible = false;
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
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
        private void btn_Save_Click(object sender, EventArgs e)
        {   
                if (Convert.ToInt32(txt_SupplierAccountingId.Text) > 0)
                {
                    if (string.IsNullOrWhiteSpace(txt_SupplierAccountingId.Text))
                    {
                        MessageBox.Show("Lütfen düzenleme yapmak istediğiniz kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    Update();
                    MessageBox.Show("Güncelleme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                if (string.IsNullOrWhiteSpace(txt_Description.Text) || string.IsNullOrWhiteSpace(cmb_ProductType.Text) || string.IsNullOrWhiteSpace(dtp_PaymentDate.Text))
                {
                    MessageBox.Show("Lütfen bilgileri eksizksiz giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Insert();
                    MessageBox.Show("Kayıt işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            GetFilterList();
            Clean();
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["SupplierAccountingId"].Value);
                txt_SupplierAccountingId.Text = Convert.ToString(SecilenId);
                SqlCommand cmd = new SqlCommand("sel_SupplierAccountingById", Connection);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                cmd.Parameters.AddWithValue("@SupplierAccountingId", SecilenId);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_Description.Text = satir["Description"].ToString();
                    cmb_ProductType.SelectedValue = Convert.ToInt32(satir["SupplierAccountingId"]);
                    nupd_Tutar.Value = Convert.ToDecimal(satir["Amount"]);
                    check_IsPaid.Checked = Convert.ToBoolean(satir["IsPaid"]);
                    if (check_IsPaid.Checked)
                    {
                        dtp_PaymentDate.Value = Convert.ToDateTime(satir["PaymentDate"]);
                        dtp_PaymentDate.Enabled = true;
                    }
                    else
                    {
                        dtp_PaymentDate.Value = DateTime.Now;
                        dtp_PaymentDate.Enabled = false;
                    }
                    MessageBox.Show("Düzenleme için gerekli bilgiler yüklendi. Lütfen değişiklikleri yapıp kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["SupplierAccountingId"].Value);
            if (id == 0)
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
                return;
            }
            if (dataGridView1.SelectedRows.Count < 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult secim = MessageBox.Show(
               "Bu hesabı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
               "Silme Onayı",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
           );
            if (secim == DialogResult.Yes)
            {
                try
                {
                    Delete(id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (Connection.State == ConnectionState.Open) Connection.Close();
                }
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            GetFilterList();
        }
    }
}
