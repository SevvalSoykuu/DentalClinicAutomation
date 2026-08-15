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

namespace ClinicalProject.View.Patien
{
    public partial class frmServiceEdit : Form
    {
        public frmServiceEdit()
        {
            InitializeComponent();
        }
        public int SecilenId { get; set; }  // Edit için 
        public int SecilenHastaId { get; set; } // Edit için 
        public int SecilenPatienId { get; set; } // Eklemek için 

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");

        private void GetDataForEdit()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select Sr.ServiceId As 'id'
,Sr.ServiceTypeId 
,Pt.PatienId as 'PatienId'
 ,Pt.Name 
 ,Pt.Surname 
 ,St.TypeName As 'Hizmet Tipi'
 ,Sr.Description As 'Açıklama'
 ,Sr.Fee 
 ,Sr.ServiceDate 
 ,Sr.PaymentDate 
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
  from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.SeviceTypeId = St.ServiceTypeId
 LEFT JOIN Patien As Pt ON Sr.PatienId = Pt.PatienId
 WHERE ServiceId =@ServiceId", Connection);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ServiceId", SecilenHastaId);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Açıklama"].ToString();
                cmb_ServiceType.SelectedValue = satir["ServiceTypeId"];
                if (satir["PaymentDate"] != DBNull.Value)
                {
                    dtp_PaymentDate.Value = Convert.ToDateTime(satir["PaymentDate"]);
                }
                if (satir["ServiceDate"] != DBNull.Value)
                {
                    dtp_ServiceDate.Value = Convert.ToDateTime(satir["ServiceDate"]);
                }
                nupd_FeePrice.Value = Convert.ToDecimal(satir["Fee"]);
                string name = satir["Name"].ToString();
                string surname = satir["Surname"].ToString();

                lblPatienName.Text = name + " " + surname;
            }
            Connection.Close();
            txtServiceId.Text = SecilenId.ToString();
            txtPatienId.Text = SecilenHastaId.ToString();
        }
        private void GetServiceTypes()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter Da = new SqlDataAdapter("Select ServiceTypeId,TypeName From ServiceTypes Order By ServiceTypeId", Connection);
            Da.Fill(dt);
            cmb_ServiceType.DataSource = null;
            cmb_ServiceType.DataSource = dt;
            cmb_ServiceType.DisplayMember = "TypeName";
            cmb_ServiceType.ValueMember = "StockTypeId";
            cmb_ServiceType.SelectedIndex = -1;
            Connection.Close();
        }
        private void frmServiceEdit_Load(object sender, EventArgs e)
        {
            GetServiceTypes();
            if (SecilenHastaId == 0)
            {
                txtPatienId.Text = SecilenPatienId.ToString();
            }
            else if (SecilenPatienId == 0)
            {
                txtPatienId.Text = SecilenHastaId.ToString();
            }
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services SET Description=@Description,ServiceTypeId=@ServiceTypeId,Fee=@Fee,IsPaid=@IsPaid,ServiceDate=@ServiceDate ,PaymentDate=@PaymentDate  ", Connection);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", cmb_ServiceType.SelectedItem);
            komut.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            komut.Parameters.AddWithValue("@IsPaid", chk_IsPaid.Checked ? 1 : 0);
            komut.Parameters.AddWithValue("@ServiceDate", dtp_ServiceDate.Value);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            komut.ExecuteNonQuery();

            Connection.Close();
        }
        private void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Services(Description,ServiceTypeId,PatienId,Fee,IsPaid,ServiceDate,PaymentDate) VALUES (@Description,@ServiceTypeId,@PatienId,@Fee,@IsPaid,@ServiceDate,@PaymentDate)", Connection);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", cmb_ServiceType.SelectedItem);
            komut.Parameters.AddWithValue("@PatienId", Convert.ToInt32(txtPatienId.Text));
            komut.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            komut.Parameters.AddWithValue("@IsPaid", chk_IsPaid.Checked ? 1 : 0);
            komut.Parameters.AddWithValue("@ServiceDate", dtp_ServiceDate.Value);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            komut.ExecuteNonQuery();
            Connection.Close();
        }

        private void chk_IsPaid_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceId.Text))
            {
                Save();
            }
            else
            {
                Update();
            }
            Temizle();
            this.Close();
        }

        private void Temizle()
        {
            txtPatienId.Text = "";
            txtServiceId.Text = "";
            txt_Description.Text = "";
            dtp_PaymentDate.Value = DateTime.Now;
            dtp_ServiceDate.Value = DateTime.Now;
            lblPatienName.Text = "";
            nupd_FeePrice.Value = 0;
            chk_IsPaid.Checked = false;
        }
    }
}
