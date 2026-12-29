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
using Clinical.Types.Contracts;
using Clinical.Orchestration;
using DevExpress.XtraPrinting.Native;

namespace ClinicalProject.View.Patien
{
    public partial class frmServiceEdit : Form
    {
        public frmServiceEdit()
        {
            InitializeComponent();
        }
        public int SecilenId { get; set; }  // Edit için 
        private ServicesOrchestration _serviceOrch = new ServicesOrchestration();

        private void GetDataForEdit()
        {
            ServicesContract service = _serviceOrch.GetServiceById( SecilenId );
            if(service != null)
            {
                txt_Description.Text = service.Description;
                cmb_ServiceType.SelectedValue = service.ServiceTypeId;
                nupd_FeePrice.Value = (decimal)service.Fee;
            }
            MessageBox.Show("Hizmet Bilgileri başarıyla getirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void GetServiceTypes()
        {
            //if (Connection.State == ConnectionState.Closed)
            //    Connection.Open();
            //DataTable dt = new DataTable();
            //SqlCommand cmd = new SqlCommand("sel_ServiceTypesByColumn", Connection);
            //cmd.CommandType = CommandType.StoredProcedure;
            //SqlDataAdapter Da = new SqlDataAdapter(cmd);
            //cmd.Parameters.AddWithValue("@Status",1);
            //Da.Fill(dt);
            //cmb_ServiceType.DataSource = null;
            //cmb_ServiceType.DataSource = dt;
            //cmb_ServiceType.DisplayMember = "TypeName";
            //cmb_ServiceType.ValueMember = "ServiceTypeId";
            //cmb_ServiceType.SelectedIndex = -1;
            //Connection.Close();
        }
        private void frmServiceEdit_Load(object sender, EventArgs e)
        {
            GetServiceTypes();
            GetDataForEdit();
        }
        private ServicesContract GetServiceFromForm()
        {
            ServicesContract service = new ServicesContract();
            service.Description = txt_Description.Text;
            service.Fee = nupd_FeePrice.Value;
            if (cmb_ServiceType.SelectedValue is int)
            {
                service.ServiceTypeId = (int)cmb_ServiceType.SelectedValue;
            }
            return service;
        }
        private void Save()
        {
            if (SecilenId > 0)
            {
                _serviceOrch.Update(GetServiceFromForm());
                MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _serviceOrch.Insert(GetServiceFromForm());
                MessageBox.Show("Kayıt başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
