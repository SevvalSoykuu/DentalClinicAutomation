using ClinicalProject.View.Accounting;
using ClosedXML.Excel;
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
            SqlCommand komut = new SqlCommand("SELECT Name, Surname FROM Employees WHERE EmployeeId = @EmployeeId ",Connection);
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
            SqlDataAdapter da = new SqlDataAdapter("Select PaymentTypeId , PaymentName from EmployeePaymentTypes order by PaymentTypeId",Connection);
            da.Fill(dt);
            cmb_PaymentType.DataSource = null;
            cmb_PaymentType.DataSource = dt;
            cmb_PaymentType.DisplayMember = "PaymentName";
            cmb_PaymentType.ValueMember = "PaymentTypeId";
            cmb_PaymentType.SelectedIndex = -1;

            Connection.Close();
        }


        private void VerileriGoster()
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
            da.SelectCommand.Parameters.AddWithValue("@DateFiltreAktif", m_checkDateFilter.Checked ? 1 : 0);
            da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", dtp_BeginTime.Value);
            da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", dtp_EndTime.Value);
           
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
        private void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand(@"Insert into EmployeePayments(EmployeeId,PaymentTypeId,Description,Amount,PaymentDate) VALUES  (@EmployeeId,@PaymentTypeId,@Description,@Amount,@PaymentDate)",Connection);
            komut.Parameters.AddWithValue("@EmployeeId",EmployeeId);
            komut.Parameters.AddWithValue("@PaymentTypeId", cmb_PaymentType.SelectedValue);
            komut.Parameters.AddWithValue("@Amount",nupd_Tutar.Value);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);

            komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();

            SqlCommand komut = new SqlCommand(@"Update EmployeePayments set Status =0 where EmployeePaymentId = @EmployeePaymentId", Connection);
            komut.Parameters.AddWithValue("@EmployeePaymentId",id);
            komut.ExecuteNonQuery();
            Connection.Close();

        }
        private void frmEmployeeAccounting_Load_1(object sender, EventArgs e)
        {
            LoadEmployeeInfo();
            LoadPaymentTypes();
            VerileriGoster();
        }
        private void Clean()
        {
            dtp_BeginTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            dtp_EndTime.AccessibilityObject.Value = DateTime.Now.ToString("yyyy-MM-dd");
            txt_Description.Text = "";
            nupd_Tutar.Value = 0;
            cmb_PaymentType.SelectedIndex = -1;
            dtp_PaymentDate.Text = DateTime.Now.ToString();
            txtEmployeeAccountingId.Text = "";
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if (cmb_PaymentType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir ödeme tipi seçin!");
                return;
            }
            if (Convert.ToInt32(txtEmployeeAccountingId.Text) > 0)
            {
                Update();
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Save();
                MessageBox.Show("Kayıt başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            VerileriGoster();
            Clean();
        }

        private void btn_Sil_Click(object sender, EventArgs e)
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
            Delete(paymentId);
            VerileriGoster();
            Clean();
        }

        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
            dataGridView1.DataSource = null;
            dataGridView1.ClearSelection();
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
        private void btn_Listele_Click(object sender, EventArgs e)
        {
            VerileriGoster();
        }
        private void m_checkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkDateFilter.Checked)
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
        private void KategorileriYukle()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    " Select PaymentTypeId ,PaymentName from EmployeePaymentTypes  Where Status=1 Order By PaymentTypeId Asc", conn);
                da.Fill(dt);
            }

            cmb_PaymentType.DataSource = null;
            cmb_PaymentType.DataSource = dt;
            cmb_PaymentType.DisplayMember = "PaymentName";
            cmb_PaymentType.ValueMember = "PaymentTypeId";
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var config = new LookupConfig(
     tableName: "EmployeePaymentTypes",
     idColumn: "PaymentTypeId",
     nameColumn: "PaymentName",
     statusColumn: "Status",
     title: "Ödeme Kategorileri",
     fieldLabel: "Ödeme Kategorisi");

            using (var frm = new frmLookupEditor(config))
                frm.ShowDialog();

            KategorileriYukle();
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
        }

        private void bttn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenId =Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

                SqlDataAdapter da = new SqlDataAdapter("Select * from EmployeePayments where EmployeePaymentId=@Id", Connection);
                da.SelectCommand.Parameters.AddWithValue("@Id", secilenId);
                DataTable dt= new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_Description.Text = satir["Description"].ToString();
                    cmb_PaymentType.SelectedValue = Convert.ToInt32(satir["PaymentTypeId"]);
                    nupd_Tutar.Value = Convert.ToDecimal(satir["Amount"]);
                    dtp_PaymentDate.Value = Convert.ToDateTime(satir["PaymentDate"]);
                }
                txtEmployeeAccountingId.Text = secilenId.ToString();
                MessageBox.Show("Düzenleme için gerekli bilgiler yüklendi. Lütfen değişiklikleri yapıp kaydedin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
