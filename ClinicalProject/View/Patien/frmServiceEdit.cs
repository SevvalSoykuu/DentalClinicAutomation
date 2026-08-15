using DocumentFormat.OpenXml.Wordprocessing;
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
,Sr.IsPaid
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
  from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.ServiceTypeId = St.ServiceTypeId
 LEFT JOIN Patien As Pt ON Sr.PatienId = Pt.PatienId
 WHERE ServiceId =@ServiceId", Connection);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ServiceId", SecilenId);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Açıklama"].ToString();
                cmb_ServiceType.SelectedValue = satir["ServiceTypeId"];
                chk_IsPaid.Checked = Convert.ToBoolean(satir["IsPaid"]);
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
        private void GetPatienName()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select 
Pt.PatienId as 'PatienId'
 ,Pt.Name 
 ,Pt.Surname 
 from Patien AS Pt
WHERE PatienId=@PatienId", Connection);
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@PatienId", SecilenPatienId);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                string name = satir["Name"].ToString();
                string surname = satir["Surname"].ToString();
                lblPatienName.Text = name + " " + surname;
            }
            Connection.Close();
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
            cmb_ServiceType.ValueMember = "ServiceTypeId";
            cmb_ServiceType.SelectedIndex = -1;
            Connection.Close();
        }
        private void frmServiceEdit_Load(object sender, EventArgs e)
        {
            GetServiceTypes();
            if (SecilenHastaId == 0)
            {
                GetPatienName();
                txtPatienId.Text = SecilenPatienId.ToString();
            }
            else if (SecilenPatienId == 0)
            {
                GetDataForEdit();
                txtPatienId.Text = SecilenHastaId.ToString();
            }
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services SET Description=@Description,ServiceTypeId=@ServiceTypeId,Fee=@Fee,IsPaid=@IsPaid,ServiceDate=@ServiceDate ,PaymentDate=@PaymentDate,UpdateDateTime =@UpdateDateTime WHERE ServiceId=@ServiceId  ", Connection);
            komut.Parameters.AddWithValue("@ServiceId",SecilenId);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
            komut.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            komut.Parameters.AddWithValue("@IsPaid", chk_IsPaid.Checked ? 1 : 0);
            komut.Parameters.AddWithValue("@ServiceDate", dtp_ServiceDate.Value);
            komut.Parameters.AddWithValue("@PaymentDate", dtp_PaymentDate.Value);
            komut.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);
            komut.ExecuteNonQuery();

            Connection.Close();
        }
        private void Save()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Services(Description,ServiceTypeId,PatienId,Fee,IsPaid,ServiceDate,PaymentDate) VALUES (@Description,@ServiceTypeId,@PatienId,@Fee,@IsPaid,@ServiceDate,@PaymentDate)", Connection);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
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
            if (chk_IsPaid.Checked)
            {
                dtp_PaymentDate.Visible = true;
            }
            else dtp_PaymentDate.Visible=false;
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceId.Text))
            {
                Save();
            }
            else if(!string.IsNullOrWhiteSpace(txtServiceId.Text))
            {
                Update();
            }
            this.Close();
        }

    
    }
}
