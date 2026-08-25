using ClinicalProject.View.Accounting;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View.Employee
{
    public partial class frmEmployeeAccounting : Form
    {
        public frmEmployeeAccounting()
        {
            InitializeComponent();
        }

        public int EmployeeId { get; set; }

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True;Connect Timeout=30");
        private void LoadEmployeeInfo()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("SELECT Name, Surname FROM Employees WHERE EmployeeId = @EmployeeId ", Connection);
            komut.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            using (SqlDataReader reader = komut.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblEmployeeName.Text = reader["Name"].ToString() + " " + reader["Surname"].ToString();
                }
            }
            Connection.Close();
        }
        private void LoadPaymentTypes()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select PaymentTypeId , PaymentName from EmployeePaymentTypes order by PaymentTypeId", Connection);
            da.Fill(dt);
            cmb_PaymentType.DataSource = null;
            cmb_PaymentType.DataSource = dt;
            cmb_PaymentType.DisplayMember = "PaymentName";
            cmb_PaymentType.ValueMember = "PaymentTypeId";
            cmb_PaymentType.SelectedIndex = -1;

            Connection.Close();
        }
        private void GetList(bool checkDate, DateTime BeginTime, DateTime EndTime)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"
        Select emp.Name As 'Personel Adı'
        ,emp.Surname As 'Personel Soyadı'
        ,ept.PaymentName As 'Ödeme Türü'
        ,EP.Description As 'Açıklama'
        ,EP.Amount As 'Tutar'
        ,EP.PaymentDate As 'Ödeme Tarihi'
        ,EP.EmployeePaymentId As 'Id'
        ,EP.InsertDateTime As 'Kayıt Tarihi'
        ,EP.UpdateDateTime As 'Güncelleme Tarihi'
        From EmployeePayments As EP
        Left Join Employees As emp On EP.EmployeeId = emp.EmployeeId
        Left Join EmployeePaymentTypes As ept On EP.PaymentTypeId = ept.PaymentTypeId
        Where EP.EmployeeId = @EmployeeId
        AND EP.Status=1
        AND (@DateFiltreAktif = 0 OR EP.InsertDateTime BETWEEN @BaslangicTarihi AND @BitisTarihi)
        Order By EP.PaymentDate Desc", Connection);

            da.SelectCommand.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            da.SelectCommand.Parameters.AddWithValue("@DateFiltreAktif", checkDate);
            da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", BeginTime);
            da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", EndTime);

            DataTable dt = new DataTable();
            da.Fill(dt);
            Connection.Close();
            //dataGridView1.Columns["Id"].Visible = false;
            int toplamKayit = dt.Rows.Count;
            decimal toplamTutarDegeri = dt.Rows.Count > 0 ? Convert.ToDecimal(dt.Compute("SUM(Tutar)", string.Empty)) : 0;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Personel Adı"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);
            DataRow toplamTutarSatiri = dt.NewRow();
            toplamTutarSatiri["Açıklama"] = $"{toplamTutarDegeri:C2}";
            dt.Rows.Add(toplamTutarSatiri);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert into EmployeePayments(EmployeeId,PaymentTypeId,Description,Amount,PaymentDate) VALUES  (@EmployeeId,@PaymentTypeId,@Description,@Amount,@PaymentDate)", Connection);
            komut.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            komut.Parameters.AddWithValue("@PaymentTypeId", cmb_PaymentType.SelectedValue);
            komut.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);

            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"Update EmployeePayments set Status =0 where EmployeePaymentId = @EmployeePaymentId", Connection);
            komut.Parameters.AddWithValue("@EmployeePaymentId", id);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Silme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void frmEmployeeAccounting_Load_1(object sender, EventArgs e)
        {
            LoadEmployeeInfo();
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
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txt_Description.Text = "";
            nupd_Tutar.Value = 0;
            cmb_PaymentType.SelectedIndex = -1;
            dtp_PaymentDate.Text = DateTime.Now.ToString();
            txt_EmployeeAccountingId.Text = "";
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
                var worksheet = WorkBook.Worksheets.Add("EmployeeAccounting");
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
                saveDialog.FileName = $"EmployeeAccointing_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";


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
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"Update EmployeePayments Set EmployeeId=@EmployeeId, PaymentTypeId=@PaymentTypeId ,Description=@Description,Amount=@Amount, PaymentDate=@PaymentDate,UpdateDateTime=@UpdateDateTime Where EmployeePaymentId=@EmployeePaymentId ", Connection);

            komut.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            komut.Parameters.AddWithValue("@PaymentTypeId", cmb_PaymentType.SelectedValue);
            komut.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            komut.Parameters.AddWithValue("@EmployeePaymentId", Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value));
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_List_Click(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void GetFilterList()
        {
            bool checkDate = check_DateFilter.Checked;
            DateTime BeginTime = dtp_BeginTime.Value;
            DateTime EndTime = dtp_EndTime.Value.AddDays(1).AddSeconds(-1);
            GetList(checkDate, BeginTime, EndTime);
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.DataSource = null;
            dataGridView1.ClearSelection();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (cmb_PaymentType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir ödeme tipi seçin!");
                return;
            }
            if (Convert.ToInt32(txt_EmployeeAccountingId.Text) > 0)
            {
                Update();
            }
            else
            {
                Insert();
            }
            GetFilterList();
            Clean();
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

                SqlDataAdapter da = new SqlDataAdapter("Select * from EmployeePayments where EmployeePaymentId=@Id", Connection);
                da.SelectCommand.Parameters.AddWithValue("@Id", secilenId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_Description.Text = satir["Description"].ToString();
                    cmb_PaymentType.SelectedValue = Convert.ToInt32(satir["PaymentTypeId"]);
                    nupd_Tutar.Value = Convert.ToDecimal(satir["Amount"]);
                    dtp_PaymentDate.Value = Convert.ToDateTime(satir["PaymentDate"]);
                }
                txt_EmployeeAccountingId.Text = secilenId.ToString();
                MessageBox.Show("Düzenleme için gerekli bilgiler yüklendi. Lütfen değişiklikleri yapıp kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["Personel Adı"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı seçin!");
                return;
            }

            if (dataGridView1.SelectedRows[0].Cells["Id"].Value == DBNull.Value)
            {
                MessageBox.Show("Bu satır bir kayıt değil, toplam satırıdır.");
                return;
            }

            int paymentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            if (paymentId == 0)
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
                Delete(paymentId);
                GetFilterList();
                Clean();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
