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
      
        private void Verilerigoster(DateTime BaslangicTarihi, DateTime BitisTarihi)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlDataAdapter Da = new SqlDataAdapter(@"Select ex.ExpenseId As 'id',
       ct.CategoryName As 'Kategori Adı',
       ex.Amount As 'Tutar',
       ex.Descriptionn As 'Açıklama',
       ex.GiderTarihi As 'Tarih'
,ex.InsertDateTime As 'Kayıt Tarihi'
,ex.UpdateDateTime As 'Güncelleme Tarihi'
       from Expenses As ex 
       left Join ExpenseCategory as ct ON ex.ExpenseCategoryId = ct.ExpenseCategoryId
       where ex.Status =1
       And(@DateFilterAktif =0 OR ex.InsertDateTime Between @BaslangicTarihi AND @BitisTarihi)
       and ex.GiderTarihi >= @BaslangicTarihi and ex.GiderTarihi <= @BitisTarihi
       Order By ex.ExpenseId desc
       ", Connection);

            Da.SelectCommand.Parameters.AddWithValue("@BaslangicTarihi", BaslangicTarihi);
            Da.SelectCommand.Parameters.AddWithValue("@BitisTarihi", BitisTarihi);
            Da.SelectCommand.Parameters.AddWithValue("@DateFilterAktif", m_checkDateFilter.Checked ? 1 : 0);

            DataTable dt = new DataTable();
            Da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();

            int toplamKayit = dt.Rows.Count;
            DataRow toplamSatir = dt.NewRow();
            toplamSatir["Kategori Adı"] = $"Kayıt Sayısı: {toplamKayit}";
            dt.Rows.Add(toplamSatir);

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = dt;
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["id"].Visible = false;

            //if (dataGridView1.Columns["id"] != null)
            //    dataGridView1.Columns["id"].FillWeight = 40;

            //if (dataGridView1.Columns["Kategori Adı"] != null)
            //    dataGridView1.Columns["Kategori Adı"].FillWeight = 100;

            //if (dataGridView1.Columns["Tutar"] != null)
            //    dataGridView1.Columns["Tutar"].FillWeight = 80;

            //if (dataGridView1.Columns["Açıklama"] != null)
            //    dataGridView1.Columns["Açıklama"].FillWeight = 180;

            //if (dataGridView1.Columns["Tarih"] != null)
            //    dataGridView1.Columns["Tarih"].FillWeight = 100;
        }
        private void btn_Listele_Click(object sender, EventArgs e)
        {

            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1); // Include the entire end date by setting it to the last second of the day 
            if (BaslangicTarihi > BitisTarihi)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.");
                return;
            }

            Verilerigoster(BaslangicTarihi, BitisTarihi);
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
        private void btn_Temizle_Click(object sender, EventArgs e)
        {
            Clean();
        }

        private void GetCategory()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlDataAdapter Da = new SqlDataAdapter("Select ExpenseCategoryId,CategoryName from ExpenseCategory", Connection);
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

            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            int kategoriId = Convert.ToInt32(cmb_Category.SelectedValue);
            decimal tutar = nupd_Tutar.Value;


            SqlCommand komut = new SqlCommand(@"Insert into Expenses (ExpenseCategoryId,Amount,Descriptionn) values (@ExpenseCategoryId , @Amount, @Description)", Connection);

            komut.Parameters.AddWithValue("@ExpenseCategoryId", kategoriId);
            komut.Parameters.AddWithValue("@Amount", tutar);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text.Trim());

            komut.ExecuteNonQuery();
            if (Connection.State == ConnectionState.Open)
            {
                Connection.Close();
            }
            MessageBox.Show("Gider başarıyla kaydedildi.");
            Clean();
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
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
            DateTime BaslangicTarihi = dtp_BeginTime.Value.Date;
            DateTime BitisTarihi = dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1);

            Verilerigoster(BaslangicTarihi, BitisTarihi);
        }
        private void Sil(int ExpenseId)
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }
            SqlCommand Komut = new SqlCommand(@"Update Expenses Set Status =0 where ExpenseId =@ExpenseId", Connection);
            Komut.Parameters.AddWithValue("@ExpenseId", ExpenseId);
            Komut.ExecuteNonQuery();
            Connection.Close();
        }
        private void btn_Sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells["Kategori Adı"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce listeden silmek istediğiniz kolonu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id;
            id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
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
                Sil(id);
                Verilerigoster(dtp_BeginTime.Value.Date, dtp_EndTime.Value.Date.AddDays(1).AddSeconds(-1));
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void Update()
        {
            if (Connection.State == ConnectionState.Closed)
            {
                Connection.Open();
            }

            SqlCommand komut = new SqlCommand(@"Update Expenses Set ExpenseCategoryId=@ExpenseCategoryId, Descriptionn=@Description, Amount=@Amount,UpdateDateTime=@UpdateDateTime where ExpenseId=@Id", Connection);
            komut.Parameters.AddWithValue("@ExpenseCategoryId", Convert.ToInt32(cmb_Category.SelectedValue));
            komut.Parameters.AddWithValue("@Description", txt_Description.Text.Trim());
            komut.Parameters.AddWithValue("@Amount", nupd_Tutar.Value);
            komut.Parameters.AddWithValue("@Id", Convert.ToInt32(txt_ExpenseId.Text));
            komut.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);

            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Bilgiler başarıyla güncellendi.");
        }

        private void bttn_Duzenle_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows[0].Cells["Kategori Adı"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen geçerli bir personel seçin.");
                return;
            }
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int secilenExpenseId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                DataTable dt = new DataTable();
                SqlDataAdapter daExpense = new SqlDataAdapter("Select * from Expenses where ExpenseId = @Id", Connection);
                daExpense.SelectCommand.Parameters.AddWithValue("@Id", secilenExpenseId);
                daExpense.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    DataRow satir = dt.Rows[0];
                    txt_ExpenseId.Text = satir["ExpenseId"].ToString();
                    txt_Description.Text = satir["Descriptionn"].ToString();
                    nupd_Tutar.Value = Convert.ToDecimal(satir["Amount"]);
                    //cmb_Category.SelectedValue = Convert.ToInt32(satir["CategoryId"]);
                    if (satir["ExpenseCategoryId"] != DBNull.Value)
                    {
                        cmb_Category.SelectedValue = Convert.ToInt32(satir["ExpenseCategoryId"]);
                    }

                }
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

        private void m_checkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkDateFilter.Checked == true)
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
                    " Select ExpenseCategoryId ,CategoryName from ExpenseCategory  Where Status=1 Order By ExpenseCategoryId Asc", conn);
                da.Fill(dt);
            }

            cmb_Category.DataSource = null;
            cmb_Category.DataSource = dt;
            cmb_Category.DisplayMember = "CategoryName";
            cmb_Category.ValueMember = "ExpenseCategoryId";
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var config = new LookupConfig(
      tableName: "ExpenseCategory",
      idColumn: "ExpenseCategoryId",
      nameColumn: "CategoryName",
      statusColumn: "Status",
      title: "Gider Kategorileri",
      fieldLabel: "Gider Kategorisi"  );

            using (var frm = new frmLookupEditor(config))
                frm.ShowDialog();

            KategorileriYukle();  // combobox'ı yenilemek için zaten yazdığın metod
        }
    }
}
