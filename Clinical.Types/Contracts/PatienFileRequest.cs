using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public  class PatienFileRequest
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool  DateFilterActive { get; set; }
        public int Status { get; set; } 
    }
}
