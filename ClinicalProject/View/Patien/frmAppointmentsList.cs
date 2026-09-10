using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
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
    public partial class frmAppointmentsList : Form
    {
        public frmAppointmentsList()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        public int SelectedPatienAppointmentId { get; set; }
        public int SelectedPatienId { get; set; }
        private void GetFilterList(string Name, string Surname, DateTime StartDate, DateTime EndDate,bool DateFilterActive,bool DeletedFilterActive,bool checkInsertDate,DateTime BeginInsertTime,DateTime EndInsertTime)
        {
            SqlCommand cmd = new SqlCommand("sel_AppointmentsByColumn",Connection);
            cmd.CommandType=CommandType.StoredProcedure;    
            cmd.Parameters.AddWithValue("@Status", DeletedFilterActive ? 0 : 1);
            cmd.Parameters.AddWithValue("@DateFilterActive", DateFilterActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@StartDateTime", StartDate);
            cmd.Parameters.AddWithValue("@EndDateTime", EndDate);
            cmd.Parameters.AddWithValue("@name", Name);
            cmd.Parameters.AddWithValue("@surname", Surname);
            cmd.Parameters.AddWithValue("@StartInsertTime",BeginInsertTime);
            cmd.Parameters.AddWithValue("@EndInsertTime",EndInsertTime);
            cmd.Parameters.AddWithValue("@InsertTimeFilter", checkInsertDate);
            if(Connection.State==ConnectionState.Closed) Connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Connection.Close();
            dataGridView1.DataSource = dt;
        }

       

        private void btn_List_Click(object sender, EventArgs e)
        {
            FilterList();
        }
        private void btn_EditPatienAppointment_Click(object sender, EventArgs e)
        {
           if(dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen bir kayıt seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information); return;
            }

            frmPatienAppointment frmPatienAppointment = new frmPatienAppointment();
            SelectedPatienAppointmentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienAppointmentId"].Value);
            SelectedPatienId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);
            frmPatienAppointment.SelectedPatienAppointmentId = SelectedPatienAppointmentId;
            frmPatienAppointment.SelectedPatienIdUpdate = SelectedPatienId;
            if(frmPatienAppointment.ShowDialog() == DialogResult.OK)
            {
                Clean();
                FilterList();
                MessageBox.Show("Güncelleme işlemi Sonlandı.");return;
            }
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Clean()
        {
            txt_SearchName.Text = "";
            txt_SearchSurname.Text = ""; check_DateFilter.Checked = false;
            check_Deleted.Checked = false;
            check_DateFilter.Checked = false;
            check_InsertDate.Checked = false;   
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
        private void frmAppointmentsList_Load(object sender, EventArgs e)
        {

            DateTime StartTime = DateTime.Today;
            DateTime EndTime= DateTime.Today.AddDays(1).AddSeconds(-1);
            DateTime StartInsertTime = DateTime.Today;
            DateTime EndInsertTime = DateTime.Today.AddDays(1).AddSeconds(-1);
            string name = txt_SearchName.Text;
            string surname = txt_SearchSurname.Text;
            GetFilterList(name, surname, StartTime, EndTime, false, false, true, StartInsertTime, EndInsertTime);
            NameTheColumns();
            this.KeyPreview = true;
            this.KeyDown += frmExitToKeyDown;
        }
        private void NameTheColumns()
        {
            dataGridView1.Columns["PatienAppointmentId"].Visible = false;
            dataGridView1.Columns["PatienFileId"].HeaderText = "Dosya Numarası";
            dataGridView1.Columns["PatienId"].Visible = false;
            dataGridView1.Columns["PatienName"].HeaderText= "Hasta Adı";
            dataGridView1.Columns["Description"].HeaderText= "Açıklama";
            dataGridView1.Columns["DoctorName"].HeaderText= "Görevli Doktor";
            dataGridView1.Columns["AppointmentDate"].HeaderText= "Randevu Tarihi";
            dataGridView1.Columns["IsSurgeryRequired"].HeaderText= "Cerrahi işlem gerekli mi";
            dataGridView1.Columns["StartTime"].HeaderText= "Randevu Saati";
            dataGridView1.Columns["EndTime"].HeaderText= "Randevu Bitiş Saati";
            dataGridView1.Columns["ProcessTime"].HeaderText= "İşlem Süresi";
            dataGridView1.Columns["InsertDateTime"].HeaderText= "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText= "Güncelleme Tarihi";
        }

        private void frmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        private void FilterList()
        {
            DateTime StartTime = dtp_BeginTime.Value;
            DateTime EndTime = dtp_EndTime.Value.AddDays(1).AddSeconds(-1);
            string name= txt_SearchName.Text;
            string surname= txt_SearchSurname.Text;
            DateTime StartInsertTime = dtp_StartInsertTime.Value;
            DateTime EndInsertTime = dtp_EndInsertTime.Value.AddDays(1).AddSeconds(-1);
            GetFilterList(name, surname, StartTime, EndTime, check_DateFilter.Checked, check_Deleted.Checked,check_InsertDate.Checked, StartInsertTime, EndInsertTime);
        }
        private void check_DateFilter_CheckedChanged(object sender, EventArgs e)
        {
            if (check_DateFilter.Checked)
            {
                dtp_BeginTime.Visible = true;
                dtp_EndTime.Visible = true;
                check_InsertDate.Checked = false;
                lbl_DateTime.Visible = true;
            }
            //else
            //{
            //    dtp_BeginTime.Visible = false;
            //    dtp_EndTime.Visible = false;
            //    check_InsertDate.Checked = true;
            //    lbl_DateTime.Visible = false;
            //}
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count<=0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz randevuyu seçiniz!","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning); return;
            }
            var SecilenId = dataGridView1.SelectedRows[0].Cells["PatienAppointmentId"].Value;
            if(SecilenId==null || SecilenId == DBNull.Value)
            {
                MessageBox.Show("Geçerli bir kayıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id=Convert.ToInt32(SecilenId);
            if(id==0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz randevuyu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult secim = MessageBox.Show(
                "Bu kaydı silmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (secim == DialogResult.Yes)
            {
                Deleted(id);
                FilterList();
            }
            else
            {
                MessageBox.Show("Silme işlemi kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Deleted(int id)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand cmd = new SqlCommand("del_Appointments", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PatienAppointmentId",id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Randevu başarı ile silindi.");
        }

        private void check_Deleted_CheckedChanged(object sender, EventArgs e)
        {
            if (check_Deleted.Checked)
            {
                btn_Delete.Visible = false;
            }
            else
                btn_Delete.Visible = true;
        }

        private void check_InsertDate_CheckedChanged(object sender, EventArgs e)
        {
            if (check_InsertDate.Checked)
            {
                dtp_StartInsertTime.Visible = true;
                dtp_EndInsertTime.Visible = true;
                lbl_InsertDate.Visible = true;
                check_DateFilter.Checked = false;
            }
            //else
            //{
            //    dtp_StartInsertTime.Visible = false;
            //    dtp_EndInsertTime.Visible = false;
            //    lbl_InsertDate.Visible = false;
            //    check_DateFilter.Checked = true;
            //}
        }

        private void btn_ExceldeAc_Click(object sender, EventArgs e)
        {
            if(dataGridView1.Rows.Count==0)
            {
                MessageBox.Show("Excele aktarılacak veri bulunamadı!","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            using (var workBook=new XLWorkbook())
            {
                var WorkSheet = workBook.Worksheets.Add("Appointments");
                for (int colmn=0;colmn<dataGridView1.Columns.Count;colmn++)
                {
                    WorkSheet.Cell(1, colmn + 1).Value = dataGridView1.Columns[colmn].HeaderText;
                    WorkSheet.Cell(1, colmn + 1).Style.Font.Bold = true;
                }
                for (int row=0;row<dataGridView1.Rows.Count;row++)
                {
                    if (dataGridView1.Rows[row].IsNewRow) continue;
                    for(int colmn=0; colmn<dataGridView1.Columns.Count; colmn++)
                    {
                        var cellValue = dataGridView1.Rows[row].Cells[colmn].Value;
                        WorkSheet.Cell(row + 2, colmn + 1).Value = cellValue?.ToString();
                    }
                }
                WorkSheet.Columns().AdjustToContents();
                SaveFileDialog savedialog = new SaveFileDialog();
                savedialog.Filter = "Excel Dosyası|*.xlcx";
                savedialog.Filter = "Excel Dosyası|*.xlcx";
                savedialog.FileName = $"PatienAppointments_{DateTime.Now:yyyMMdd.HHmm}.xlsx";
                if (savedialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        workBook.SaveAs(savedialog.FileName);
                        MessageBox.Show("Excel dosyası oluşturuldu.");
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = savedialog.FileName,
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
        private void btn_AddAppointment_Click(object sender, EventArgs e)
        {
            frmPatienAppointment frmPatienAppointment = new frmPatienAppointment();
            frmPatienAppointment.ShowDialog();
           
        }

        private void btn_CreateFile_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen bir randevu seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dataGridView1.SelectedRows[0].Cells["PatienFileId"].Value != DBNull.Value)
            {
                MessageBox.Show("Seçmiş Olduğunuz hastanın zaten bir dosyası var!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmPatienFile frmPatienFile = new frmPatienFile();
            SelectedPatienId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienId"].Value);
            int SelectedPatienAppointmentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PatienAppointmentId"].Value);
            frmPatienFile.PatienId = SelectedPatienId;
            frmPatienFile.SelectedPatienAppointmentId = SelectedPatienAppointmentId;
            if (frmPatienFile.ShowDialog() == DialogResult.OK && frmPatienFile.PatienFileId != 0)
            {
                UpdateAppointmentFileId(SelectedPatienAppointmentId,frmPatienFile.PatienFileId);
                FilterList();
            }
        }
        private void UpdateAppointmentFileId(int selectedPatienAppointmentId, int patienFileId)
        {
            if (Connection.State == ConnectionState.Closed) Connection.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Appointments SET PatienFileId =@PatienFileId WHERE PatienAppointmentId =@PatienAppointmentId", Connection);
            cmd.Parameters.AddWithValue("@PatienFileId", patienFileId);
            cmd.Parameters.AddWithValue("@PatienAppointmentId", selectedPatienAppointmentId);
            cmd.ExecuteNonQuery();
            Connection.Close();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex< 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["PatienAppointmentId"].Value == DBNull.Value)
                return;

            if (row.Cells["PatienFileId"].Value == null || row.Cells["PatienFileId"].Value == DBNull.Value)
            {
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
            }

            else if (row.Cells["AppointmentDate"].Value != DBNull.Value && row.Cells["AppointmentDate"].Value != null)
            {
                DateTime appointmentDate = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
                if (appointmentDate < DateTime.Now)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Yellow;
                }
            }
           

        }
    }
}
