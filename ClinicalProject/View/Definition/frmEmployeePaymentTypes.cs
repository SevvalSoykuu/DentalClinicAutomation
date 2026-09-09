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

namespace ClinicalProject.View.Employee
{
    public partial class frmEmployeePaymentTypes : Form
    {
        public frmEmployeePaymentTypes()
        {
            InitializeComponent();
        }

        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void GetList(bool checkDeleted)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("sel_EmpPaymentTypesByColumn",Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status", checkDeleted);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Connection.Close();
           
        }

        private void GridButonlariniGoster()
        {
            if (dataGridView1.Columns.Contains("colUpdate")) return;
            DataGridViewButtonColumn colUpdate = new DataGridViewButtonColumn();
            colUpdate.Name = "colUpdate";
            colUpdate.HeaderText = "Güncelle";
            colUpdate.Text = "Güncelle";
            colUpdate.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn colDelete = new DataGridViewButtonColumn();
            colDelete.Name = "colDelete";
            colDelete.HeaderText= "Sil";
            colDelete.Text = "Sil";
            colDelete.UseColumnTextForButtonValue = true;

            dataGridView1.Columns.Add(colUpdate);
            dataGridView1.Columns.Add(colDelete);
            dataGridView1.Columns["colUpdate"].Width = 50;
            dataGridView1.Columns["colDelete"].Width = 50;
            colUpdate.DisplayIndex = 0;
            colDelete.DisplayIndex = 1;
        }

        private void frmEmployeePaymentTypes_Load(object sender, EventArgs e)
        {
            GetFilterList();
            dataGridView1.AllowUserToAddRows = false;
        }

        private void GetFilterList()
        {
            GetList(!check_Deleted.Checked);
            GridButonlariniGoster();
            dataGridView1.Columns["colDelete"].HeaderText = check_Deleted.Checked ? "Geri Yükle" : "Sil";
            ((DataGridViewButtonColumn)dataGridView1.Columns["colDelete"]).Text = check_Deleted.Checked ? "Geri Yükle" : "sil";
            GetColumns();
        }
        private void GetColumns()
        {
            dataGridView1.Columns["PaymentTypeId"].Visible=false;
            dataGridView1.Columns["PaymentName"].HeaderText = "Ödeme Tipi";
            dataGridView1.Columns["InsertDateTime"].HeaderText = "Kayıt Tarihi";
            dataGridView1.Columns["UpdateDateTime"].HeaderText = "Güncelleme Tarihi";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int id = dataGridView1.Rows[e.RowIndex].Cells["PaymentTypeId"].Value != null
               ? Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["PaymentTypeId"].Value)
               : 0;
            string ColumnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (ColumnName == "colDelete")
                SilveyaGeriYukle(id);
            else if (ColumnName == "colUpdate")
                GuncelleyeHazırla(e.RowIndex, id);
        }

        private void GuncelleyeHazırla(int rowIndex, int id)
        {
            txt_Deger.Text = dataGridView1.Rows[rowIndex].Cells["PaymentName"].Value.ToString();
            txt_Id.Text = id.ToString();
        }

        private void SilveyaGeriYukle(int id)
        {
            bool ShowDeleted = check_Deleted.Checked;   
            int newstatus = ShowDeleted ? 1 : 0;
            string message = ShowDeleted ? "Geri yüklemek istediğinize emin misiniz?" : "Silmek istediğinize emin misiniz?";
            if (MessageBox.Show(message, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("del_EmpPaymentTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Status", newstatus);
            cmd.Parameters.AddWithValue("@PaymentTypeId", id);
            cmd.ExecuteNonQuery();
            Connection.Close();
            if (newstatus == 0)
            {
                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kayıt başarıyla geri yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
                GetFilterList();
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            GetFilterList();
        }
        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(txt_Deger.Text))
            {
                MessageBox.Show("Çalışan tipi boş olamaz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Id.Text))
            {
                Insert();
            }
            else
            {
                Update();
            }
            Clean();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("upt_EmpPaymentTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PaymentName", txt_Deger.Text);
            cmd.Parameters.AddWithValue("@PaymentTypeId", Convert.ToInt32(txt_Id.Text));
            cmd.Parameters.AddWithValue("@UpdateDateTime", DateTime.Now);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Insert()
        {
           if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_EmpPaymentTypes", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PaymentName", txt_Deger.Text);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt işlemi tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Clean()
        {
            txt_Deger.Text = "";
            check_Deleted.Checked = false;
            txt_Id.Text = "";
            GetFilterList();
        }

        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }
    }
}
