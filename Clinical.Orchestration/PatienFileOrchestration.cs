using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinical.Business;
using Clinical.Types.Contracts;

namespace Clinical.Orchestration
{
    public class PatienFileOrchestration
    {
        private PatienFileBusiness _ptFileBusiness = new PatienFileBusiness();
        private AppointmentBusiness _appointmentBusiness = new AppointmentBusiness();

        public int CreatePatienFile(int patienId, int appointmentId)
        {
            if (patienId <= 0)
                throw new ArgumentException("Lütfen hasta seçiniz.");
            int newFileId = _ptFileBusiness.Insert(patienId);
            if (appointmentId > 0)
                _appointmentBusiness.UpdateAppointmentFileId(appointmentId, newFileId);
            return newFileId;
        }
        public void DeletePatienFile(int PatienFileId, int appointmentId)
        {
            if (PatienFileId <= 0)
                throw new ArgumentException("Lütfen geçerli bir hasta dosyası seçiniz.");
            _ptFileBusiness.Delete(PatienFileId);
            if (appointmentId > 0)
                _appointmentBusiness.DeleteAppointmentsForFile(appointmentId);
        }
        public List<PatienFileContract> GetPatienFileList(PatienFileRequest filter)
        {
            if (filter == null)
                filter = new PatienFileRequest();
            return _ptFileBusiness.GetPatienFileByColumn(filter);
        }
        public PatienFileContract GetPatienFileById(int GetPatienFileByPatienId)
        {
            if (GetPatienFileByPatienId <= 0)
                throw new ArgumentException("Lütfen geçerli bir hasta seçiniz.");
            return _ptFileBusiness.GetPatienFileById(GetPatienFileByPatienId);
        }
        public int Insert(int PatienId)
        {
            return _ptFileBusiness.Insert(PatienId);
        }
        public void UpdateAppointmentForFile(int PatienFileId, int SelectedPatienAppointmentId)
        {
            _appointmentBusiness.UpdateAppointmentFileId(PatienFileId, SelectedPatienAppointmentId);
        }

        public void Delete(int PatienFileId)
        {
            if (PatienFileId <= 0)
                throw new ArgumentException("Lütfen geçerli bir hasta dosyası seçiniz.");
            _ptFileBusiness.Delete(PatienFileId);
        }
    }
}
