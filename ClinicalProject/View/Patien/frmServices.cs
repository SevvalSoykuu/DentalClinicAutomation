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
 ,Pt.Name As 'Hasta adı'
 , St.TypeName As 'Servis Tipi'
 ,Pt.Surname As 'Soyadı'
 ,Sr.Description As 'Açıklama'
 ,Sr.Fee As 'Ücret'
 ,Sr.ServiceDate As 'Hizmet Tarihi'
 ,Sr.InsertDateTime As 'Kayıt Tarihi'
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
  from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.SeviceTypeId = St.ServiceTypeId
 LEFT JOIN Patien As Pt ON Sr.PatienId = Pt.PatienId
 Where Sr.Status =@Status
 Order By InsertDateTime", Connection);
            da.SelectCommand.Parameters.AddWithValue("@Status",m_checkDeleted.Checked ? 1:0);
            DataTable dt=new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
            dataGridView1.Columns["id"].Width = 2;
            dataGridView1.Columns["id"].MinimumWidth = 2;
            dataGridView1.Columns["id"].AutoSizeMode=DataGridViewAutoSizeColumnMode.AllCells;

            Connection.Close();
        }
        private void frmServices_Load(object sender, EventArgs e)
        {
            verileriGoster();
        }

        private void m_checkDeleted_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
