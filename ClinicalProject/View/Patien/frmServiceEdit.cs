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

        SqlConnection Connection = new SqlConnection(@"Data Source=SEVVALL\MSSQLSERVER2;Initial Catalog =Hastane;Integrated Security=True;Connect Timeout=30");
        private void GetDataForEdit()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlDataAdapter da = new SqlDataAdapter(@"Select Sr.ServiceId As 'id'
,Sr.ServiceTypeId 
 ,St.TypeName As 'Hizmet Tipi'
 ,Sr.Description As 'Açıklama'
 ,Sr.Fee 
 ,Sr.UpdateDateTime As 'Güncelleme Tarihi'
  from Services AS Sr 
 LEFT JOIN ServiceTypes As St ON Sr.ServiceTypeId = St.ServiceTypeId
 WHERE ServiceId =@ServiceId
Order By St.TypeName asc", Connection); 
            DataTable dt = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ServiceId", SecilenId);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Açıklama"].ToString();
                cmb_ServiceType.SelectedValue = satir["ServiceTypeId"];
                nupd_FeePrice.Value = Convert.ToDecimal(satir["Fee"]);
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
            GetDataForEdit();
        }
        private void Update()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("UPDATE Services SET Description=@Description,ServiceTypeId=@ServiceTypeId,Fee=@Fee,UpdateDateTime =@UpdateDateTime WHERE ServiceId=@ServiceId  ", Connection);
            komut.Parameters.AddWithValue("@ServiceId",SecilenId);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
            komut.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            komut.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);
            komut.ExecuteNonQuery();

            Connection.Close();
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Services(Description,ServiceTypeId,Fee) VALUES (@Description,@ServiceTypeId,@Fee )", Connection);
            komut.Parameters.AddWithValue("@Description", txt_Description.Text);
            komut.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
            komut.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            komut.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            Save();
            this.Close();
        }

        private void Save()
        {
            if (SecilenId > 0)
            {
                Update();
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Insert();
            }
        }
    }
}
