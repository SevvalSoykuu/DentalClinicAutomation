using Clinical.Business;
using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Orchestration
{
    public class AppointmentOrchestration
    {
        private AppointmentBusiness _AppointmentBusiness = new AppointmentBusiness();
        public List<AppointmentContract> GetAppointmentList(AppointmentRequest filter)
        {
            if (filter == null)
                filter = new AppointmentRequest();
            return _AppointmentBusiness.GetAppointmentsByColumn(filter);
        }
        public AppointmentContract GetAppointmentById(int PatienAppointmentId)
        {
            ValidateId(PatienAppointmentId,"Lütfen geçerli bir randevu seçiniz.");
            return _AppointmentBusiness.GetAppointmentById(PatienAppointmentId);
        }
        public void DeleteAppointment(int PatienAppointmentId)
        {
            ValidateId(PatienAppointmentId,"Lütfen geçerli bir randevu seçiniz.");
             _AppointmentBusiness.Delete(PatienAppointmentId);
        }
        private void Validate(AppointmentContract a)
        {
            if(a==null) throw new ArgumentException("Randevu bilgisi boş olamaz.");
            if(a.PatienId<=0) throw new ArgumentException("Lütfen hasta seçiniz.");
            if (a.EmployeeId <= 0) throw new ArgumentException("Lütfen personel seçiniz");
            if (a.StartTime == null) throw new ArgumentException("Lütfen geçerli bir randevu saati seçiniz.");
            if(a.EndTime == null) throw new ArgumentException("Lütfen geçerli bir randevu bitiş saati seçiniz.");
            if (a.StartTime > a.EndTime) throw new ArgumentException("Bitiş saati, başlangıç saatinden önce olamaz.");
            if(a.AppointmentDate == null) throw new ArgumentException("Lütfen geçerli bir randevu tarihi seçiniz.");
            if(a.Description !=null && a.Description.Length>250) throw new Exception("Açıklama alanı 250 karakterden uzun olamaz.");
        }
        private void ValidateId(int id ,string Message)
        {
            if(id<=0) throw new ArgumentException(Message);
        }
        public void InsertAppointment(AppointmentContract appointment)
        {
            Validate(appointment);
            _AppointmentBusiness.Insert(appointment);
        }
        public bool HasPatienFile(int PatienAppointmentId)
        {
            AppointmentContract a = _AppointmentBusiness.GetAppointmentById(PatienAppointmentId);
            return a != null && a.PatienFileId > 0;
        }
        public void UpdateAppointment(AppointmentContract appointment)
        {
            Validate(appointment); 
            _AppointmentBusiness.Update(appointment);
        }
        public void UpdateAppointmentFileId(int selectedPatienAppointmentId,int PatienFileId)
        {
            if (selectedPatienAppointmentId <= 0)
                throw new ArgumentException("lütfen önce bir randevu seçiniz.");
            if (PatienFileId <= 0)
                throw new ArgumentException("Geçerli bir dosya seçilmedi");
            if(_AppointmentBusiness.GetAppointmentById(selectedPatienAppointmentId) == null)
            {
                throw new ArgumentException("Randevu bulunamadı.");
            }
            _AppointmentBusiness.UpdateAppointmentFileId(selectedPatienAppointmentId,PatienFileId);
        }

        public void DeleteAppointmentsForFile(int SelectedPatienAppointmentId)
        {
            _AppointmentBusiness.DeleteAppointmentsForFile(SelectedPatienAppointmentId);
        }
    }
}
