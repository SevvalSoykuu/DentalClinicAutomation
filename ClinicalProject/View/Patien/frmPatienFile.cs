using Clinical.Orchestration;
using Clinical.Types.Contracts;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicalProject.View.Patien
{
    public partial class frmPatienFile : Form
    {
        public frmPatienFile()
        {
            InitializeComponent();
        }
        public int SelectedPatienId;  //Hasta bul için 
        public int PatienId { get; set; }  // Listeden seçtiğimiz hasta
        public int PatienFileId { get; set; }  // listeden seçtiğimiz hastanın dosya idsi
        public int SelectedPatienAppointmentId { get; set; } // Randevu tablosundan gelen randevu idsi

        private PatienFileOrchestration _ptFileOrch = new PatienFileOrchestration();
        private AppointmentOrchestration _appointmentOrch = new AppointmentOrchestration();
        private PatienFileContract _ptFileContract = new PatienFileContract();
        private PatienOrchestration _patienOrch = new PatienOrchestration();

        private void GetPatienInfo(int secilenHastaId)
        {
            PatienContract patien = _patienOrch.GetPatienById(secilenHastaId);
            if (patien != null)
            {
                txt_Adres.Text = patien.Adress;
                txt_PatienName.Text = patien.Name;
                txt_PatienSurname.Text = patien.Surname;
                txt_PhoneNumber.Text = patien.Phone;
            }
        }
        private void frmPatienFile_Load(object sender, EventArgs e)
        {
            if (PatienFileId != 0 && PatienId != 0) // Burada hasta doyası da hasta da var ise
            {
                SelectedPatienId = PatienId;
                txt_PatienId.Text = PatienId.ToString();
                txt_PatienFileId.Text = PatienFileId.ToString();
                btn_PatienFileInsert.Enabled = false;
                btn_PatienSearch.Enabled = false;
                GetPatienInfo(PatienId);
            }
            else if (PatienFileId == 0 && PatienId != 0) // Burada Hasta dosyası yok ama hasta var ise
            {
                SelectedPatienId = PatienId;
                txt_PatienId.Text = PatienId.ToString();
                btn_PatienFileInsert.Enabled = true;
                btn_PatienSearch.Enabled = false;
                GetPatienInfo(PatienId);
            }

            this.KeyPreview = true;
            this.KeyDown += frmExitToKeyDown;
        }
        private void frmExitToKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btn_Exit.PerformClick();
            }
        }
        public bool Insert()
        {
            try
            {
                int newId = _ptFileOrch.CreatePatienFile(SelectedPatienId, SelectedPatienAppointmentId);
                PatienFileId = newId;
                txt_PatienFileId.Text = newId.ToString();
                MessageBox.Show("Hasta dosyası başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
        private void Clean()
        {
            txt_Adres.Text = "";
            txt_PatienFileId.Text = "";
            txt_PatienName.Text = "";
            txt_PatienSurname.Text = "";
            txt_PhoneNumber.Text = "";
            txt_PatienId.Text = "";
            SelectedPatienId = 0;
            PatienFileId = 0;
            PatienId = 0;
        }
        private void btn_PatienFileInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_PatienName.Text))
            {
                MessageBox.Show("Lütfen önce kayıtlı bir hasta seçiniz!"); return;
            }
            if (Insert())
            {
                btn_PatienFileInsert.Enabled = false;
                btn_PatienSearch.Enabled = false;
                this.DialogResult = DialogResult.OK;
            }
        }
        private void Delete()
        {
            if(!int.TryParse(txt_PatienFileId.Text,out int id))
            {
                MessageBox.Show("Silinecek bir dosya seçili değil.");
                return;
            }
            _ptFileOrch.DeletePatienFile(id,SelectedPatienAppointmentId);
            MessageBox.Show("Silme işlemi başarılı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btn_PatienFileCancel_Click(object sender, EventArgs e)
        {
            DialogResult secim = MessageBox.Show(
              "Bu Dosyayı iptal etmek istediğinize emin misiniz? Bu işlem geri alınamaz!",
              "İptal Onayı",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning
          );
            if (secim == DialogResult.Yes)
            {
                try
                {
                    Delete();

                    btn_PatienFileInsert.Enabled = true;
                    btn_PatienSearch.Enabled = true;
                    Clean();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }
        private void btn_PatienSearch_Click(object sender, EventArgs e)
        {
            frmPatientSelection frmPatientSelection = new frmPatientSelection();
            if (frmPatientSelection.ShowDialog() == DialogResult.OK)
            {
                SelectedPatienId = frmPatientSelection.SelectedPatienId;
                txt_PatienId.Text = SelectedPatienId.ToString();
                GetPatienInfo(SelectedPatienId);
                btn_PatienFileInsert.Enabled = true;
                btn_PatienFileCancel.Enabled = false;
                PatienId = SelectedPatienId;
            }
        }
        private void btn_Clean_Click(object sender, EventArgs e)
        {
            Clean();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
