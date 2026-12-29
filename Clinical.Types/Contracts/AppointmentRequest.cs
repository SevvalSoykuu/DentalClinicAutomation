using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class AppointmentRequest
    {
        public bool DateFilterActive { get; set; }
        public bool InsertTimeFilter {  get; set; }
        public bool DeletedFilterActive {  get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public DateTime? StartInsertTime { get; set; }
        public DateTime? EndInsertTime { get; set; }
        public string  name { get; set; }
        public string surname { get; set; }

    }
}
