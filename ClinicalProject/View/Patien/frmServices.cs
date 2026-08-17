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
            da.SelectCommand.Parameters.AddWithValue("@Status",m_checkDeleted.Checked ? 0:1);
            DataTable dt=new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            Connection.Close();

            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode=DataGridViewAutoSizeColumnMode.AllCells;
        }
        private void frmServices_Load(object sender, EventArgs e)
        {
            verileriGoster();
        }
        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            if (m_checkDeleted.Checked)
            {
                pb_Delete.Visible = false;
            }
            else
                pb_Delete.Visible = true;
                verileriGoster();
        }
        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Lütfen önce listeden bir Hizmet seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information) ; return ;    
            }
            int SecilenId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.SecilenId=SecilenId;
            frmServiceEdit.ShowDialog();
            
        }

        private void Delete(int id)
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services Status=0 WHERE ServiceId=@ServiceId",Connection);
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

        }

        private void bttnAddService_Click(object sender, EventArgs e)
        {
            frmServiceEdit frmServiceEdit = new frmServiceEdit();
            frmServiceEdit.ShowDialog();
        }
    }
}
