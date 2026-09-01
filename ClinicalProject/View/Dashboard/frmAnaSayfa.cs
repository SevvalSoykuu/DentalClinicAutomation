
using ClinicalProject.View.Accounting;
using ClinicalProject.View.Dashboard;
using ClinicalProject.View.Patien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ClinicalProject.View
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }

      //  SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        //private void ToplamHasta()
        //{
        //    if (Connection.State == ConnectionState.Closed)
        //    {
        //        Connection.Open();
        //    }

        //    SqlDataAdapter Da = new SqlDataAdapter(@"Select Count(PatienId) as KisiSayisi  from Patien 
        //    where status =1", Connection);

        //   DataTable dt = new DataTable();
        //   label5.Text = Da.SelectCommand.ExecuteScalar().ToString();  // ExecuteScalar() methodu, sorgudan dönen ilk satırın ilk sütunundaki değeri döndürür. Bu durumda, toplam hasta sayısını almak için kullanılır.

        //    Connection.Close();
        //}

        private Form  aktifForm = null;
        private void FormYukle(Form yeniForm)
        {
            if (aktifForm != null)
            {
                PanelContent.Controls.Remove(aktifForm);
                aktifForm.Close();
                aktifForm.Dispose();
                aktifForm = null;
            }
            pnlAnaSayfaIcerik1.Visible = false;

            aktifForm = yeniForm;
            yeniForm.TopLevel = false;
            yeniForm.FormBorderStyle = FormBorderStyle.None;
            yeniForm.Dock = DockStyle.Fill;

            PanelContent.Controls.Add(yeniForm);
            yeniForm.BringToFront();
            yeniForm.Show();
        }
        private void bttn_Employee_Click(object sender, EventArgs e)
        {
            FormYukle(new frmEmployee());
        }
        private void bttn_Tracking_Click(object sender, EventArgs e)
        {
           FormYukle(new frmTracking());
        }
        private void giderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmExpenses());
        }
        private void personelKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmEmployee());
        }
        private void hastaKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmPatien());
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //if (aktifForm != null)
            //{
            //    PanelContent.Controls.Remove(aktifForm);
            //    aktifForm.Close();
            //    aktifForm.Dispose();
            //    aktifForm = null;
            //}
            //pnlAnaSayfaIcerik1.Visible = true;
            //pnlAnaSayfaIcerik1.BringToFront();
        }

        private void stokGirişToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmStocks());
        }

        private void tedarikçilerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmSupplier());
        }

        private void tanımlamalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmDefinitions());
        }

     
        private void hizmetlerToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormYukle(new frmServices());
        }

        private void hastaDosyalarıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmPatienFileList());
        }

        private void hastaDosyaKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmPatienFile());
        }

        private void stokEkleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form form = new frmStockEdit();
            form.ShowDialog();
        }
        public void AnaSayfaGoster()
        {
            PanelContent.Controls.Clear();
            pnlAnaSayfaIcerik1.Dock = DockStyle.Fill;
            PanelContent.Controls.Add(pnlAnaSayfaIcerik1);
            pnlAnaSayfaIcerik1.Visible = true;
        }

        private void bttn_BackToHomePage_Click(object sender, EventArgs e)
        {
            if (aktifForm != null)
            {
                PanelContent.Controls.Remove(aktifForm);
                aktifForm.Close();
                aktifForm.Dispose();
                aktifForm = null;
            }
            pnlAnaSayfaIcerik1.Visible = true;
            pnlAnaSayfaIcerik1.BringToFront();
        }

        private void randevuEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmPatienAppointment());
        }

        private void randevuListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmAppointmentsList());
        }

        private void stokListesiStoredProcedureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormYukle(new frmStocks_StoredProcedure());
        }
    }
}
