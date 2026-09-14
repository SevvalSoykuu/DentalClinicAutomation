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
            SqlCommand cmd = new SqlCommand("sel_ServicesById", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd); 
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@ServiceId", SecilenId);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow satir = dt.Rows[0];
                txt_Description.Text = satir["Description"].ToString();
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
            SqlCommand cmd = new SqlCommand("sel_ServiceTypesByColumn", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter Da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Status",1);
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
            SqlCommand cmd = new SqlCommand("upt_Services", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceId",SecilenId);
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
            cmd.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            cmd.Parameters.AddWithValue("@UpdateDateTime",DateTime.Now);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Connection.Close();
        }
        private void Insert()
        {
            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
            SqlCommand cmd = new SqlCommand("insert_Services", Connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Description", txt_Description.Text);
            cmd.Parameters.AddWithValue("@ServiceTypeId", ((DataRowView)cmb_ServiceType.SelectedItem)["ServiceTypeId"]);
            cmd.Parameters.AddWithValue("@Fee", nupd_FeePrice.Value);
            cmd.ExecuteNonQuery();
            Connection.Close();
            MessageBox.Show("Kayıt başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Save()
        {
            if (SecilenId > 0)
            {
                Update();
            }
            else
            {
                Insert();
            }
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            Save();
            this.Close();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
