using Clinical.Orchestration;
using Clinical.Types.Contracts;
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
    public partial class frmPatienAppointment : Form
    {
        public frmPatienAppointment()
        {
            InitializeComponent();
        }
        public int SelectedPatienAppointmentId { get; set; }
        public int SelectedPatienIdUpdate { get; set; }
        private int SelectedPatienId { get; set; }
        private int SelectedPatienFileId { get; set; }

        private PatienOrchestration _PatienOrch = new PatienOrchestration();
        private AppointmentOrchestration _AppointmentOrch = new AppointmentOrchestration();
        private EmployeeTypeDrOrchestration _EmployeeTypeOrch = new EmployeeTypeDrOrchestration();  
        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatientSelection frmPatientSelection = new frmPatientSelection();
            if (frmPatientSelection.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatientSelection.SelectedPatienId;
                txt_PatienId.Text = SelectedPatienId.ToString();
                GetPatienInfo(SelectedPatienId);
            }
        }
        private void GetPatienInfo(int selectedPatienId)
        {
            PatienContract patien = _PatienOrch.GetPatienById(selectedPatienId);
            if (patien != null)
            {
                txt_Adress.Text = patien.Adress.ToString();
                txt_PatienName.Text = patien.Name;
                txt_PatienSurname.Text = patien.Surname;
                txt_PhoneNumber.Text = patien.Phone.ToString();
            }
        }
        private AppointmentContract GetAppointmentFromForm()
        {
            AppointmentContract a = new AppointmentContract();
            a.PatienAppointmentId =int.TryParse(txt_PatienAppointmentId.Text, out int appId) ? appId : 0;
            a.AppointmentDate = dtp_AppointmentTime.Value;
            a.Description = txt_Description.Text;
            a.PatienFileId = SelectedPatienFileId==0 ? (int?)null:SelectedPatienFileId;
            if (cmb_Employee.SelectedValue is int)
            {
                a.EmployeeId = (int)cmb_Employee.SelectedValue;
            }
            if (cmb_AppointmentEndHour.SelectedIndex > -1)
            {
                a.EndTime = TimeSpan.Parse(cmb_AppointmentEndHour.Text);
            }
            if (cmb_AppointmentStartHour.SelectedIndex > -1)
            {
                a.StartTime = TimeSpan.Parse(cmb_AppointmentStartHour.Text);
            }
            a.IsSurgeryRequired = check_RequiresSurgery.Checked;
            a.PatienId = SelectedPatienId;
            return a;
        }
        private bool Insert()
        {
            try
            {
                _AppointmentOrch.InsertAppointment(GetAppointmentFromForm());
                MessageBox.Show("Kayıt başarıyla Eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
           catch(ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        private void Clean()
        {
            txt_Adress.Text = "";
            txt_Description.Text = "";
            txt_PatienAppointmentId.Text = "";
            txt_PatienId.Text = "";
            txt_PatienName.Text = "";
            txt_PatienSurname.Text = "";
            txt_PhoneNumber.Text = "";
            dtp_AppointmentTime.Value = DateTime.Now;
            cmb_Employee.SelectedIndex = -1;
            cmb_AppointmentEndHour.SelectedIndex = -1;
            cmb_AppointmentStartHour.SelectedIndex = -1;
            check_RequiresSurgery.Checked = false;
        }
        private void btn_PatienAppointmentInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_PatienAppointmentId.Text))
            {
                if (Insert()) Clean();
            }
        }
        private void Update()
        {
            TimeSpan StartTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentStartHour.Text) || !TimeSpan.TryParse(cmb_AppointmentStartHour.Text, out StartTime))
            {
                MessageBox.Show("Lütfen geçerli bir randevu saati seçiniz.");
                return;
            }
            TimeSpan EndTime;
            if (string.IsNullOrWhiteSpace(cmb_AppointmentEndHour.Text) || !TimeSpan.TryParse(cmb_AppointmentEndHour.Text, out EndTime))
            {
                MessageBox.Show("Lütfen geçerli bir randevu bitiş saati seçiniz.");
                return;
            }
            if (StartTime > EndTime)
            {
                MessageBox.Show("Randevu bitiş saati, başlangıç saatinden önce olamaz.");
                return;
            }
            _AppointmentOrch.UpdateAppointment(GetAppointmentFromForm());
            MessageBox.Show("Güncelleme işlemi başarıyla tamamlandı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void frmPatienAppointment_Load(object sender, EventArgs e)
        {
            GetEmployees();
            if (SelectedPatienAppointmentId != 0 && SelectedPatienIdUpdate != 0)
            {
                btn_Update.Enabled = true;
                btn_PatienAppointmentInsert.Enabled = false;
                txt_PatienAppointmentId.Text = SelectedPatienAppointmentId.ToString();
                txt_PatienId.Text = SelectedPatienIdUpdate.ToString();
                GetPatienInfo(SelectedPatienIdUpdate);
                GetAppointmentInfo(SelectedPatienAppointmentId);
            }
            else
            {
                btn_Update.Enabled = false;
                btn_PatienAppointmentCancel.Enabled = false;
            }
        }
        private void GetAppointmentInfo(int selectedPatienAppointmentId)
        {
            AppointmentContract appointment =_AppointmentOrch.GetAppointmentById(selectedPatienAppointmentId);
            if(appointment != null)
            {
                txt_Description.Text = appointment.Description;
                cmb_AppointmentEndHour.SelectedItem = appointment.EndTime?.ToString(@"hh\:mm");
                cmb_AppointmentStartHour.SelectedItem=appointment.StartTime?.ToString(@"hh\:mm");
                check_RequiresSurgery.Checked= appointment.IsSurgeryRequired;
                dtp_AppointmentTime.Value = appointment.AppointmentDate ?? DateTime.Now;
                cmb_Employee.SelectedValue = appointment.EmployeeId;

            }
            SelectedPatienFileId = appointment.PatienFileId ?? 0;
        }
        private void GetEmployees()
        {
            List<EmployeeTypeDrContract> list = _EmployeeTypeOrch.GetEmployeeTypeList();
            cmb_Employee.DataSource = null;
            cmb_Employee.DisplayMember = "EmployeeName";
            cmb_Employee.ValueMember = "EmployeeId";
            cmb_Employee.DataSource = list;
            cmb_Employee.SelectedIndex = -1;
        }
        private void btn_PatienAppointmentCancel_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show("Bu Randevuyu silmek istediğinize emin misiniz?", "İptal Onayı.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (secim == DialogResult.Yes)
            {
                try
                {
                    _AppointmentOrch.DeleteAppointment(SelectedPatienAppointmentId);
                    Clean();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txt_PatienAppointmentId.Text))
            {
                btn_PatienAppointmentCancel.Enabled = true;
                Update();
                Clean();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
