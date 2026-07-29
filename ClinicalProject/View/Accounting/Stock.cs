using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;    

namespace ClinicalProject.View.Accounting
{
    public partial class Stock : Form
    {
        public Stock()
        {
            InitializeComponent();
        }
        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        private void verilerigoster()
        {
            Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"",Connection);



        }
        private void Stock_Load(object sender, EventArgs e)
        {

        }
    }
}
