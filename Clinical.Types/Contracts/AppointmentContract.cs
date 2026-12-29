using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class AppointmentContract
    {
        
        public int PatienAppointmentId { get; set; }
        public int PatienId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public int Status { get; set; }
        public DateTime? InsertDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string Description { get; set; }
        public int? PatienFileId { get; set; }
        public bool IsSurgeryRequired { get; set; }
        public string ProcessTime { get; set; }
        public string PatienName { get; set; }
        public string DoctorName { get; set; }

    }
}
