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
    public partial class frmEmployeeTypes : Form
    {
        public frmEmployeeTypes()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection("Data Source=SEVVALL\\MSSQLSERVER2;Initial Catalog=Hastane;Integrated Security=True");
        private void VerileriGoster()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@" Select EmployeeTypeId 
 ,TypeName As 'Çalışan Tipi'
 ,InsertDateTime As 'Kayıt Tarihi' 
 ,UpdateDateTime AS 'Güncelleme Tarihi'
 WHERE(@CheckDeleted = 1 OR Status =1)
  from EmployeeTypes 
 ", Connection);
            da.SelectCommand.Parameters.AddWithValue("@CheckDeleted", m_checkDeleted.Checked ? 1:0);


            Connection.Close();
        }
        private void frmEmployeeTypes_Load(object sender, EventArgs e)
        {

        }
    }
}
