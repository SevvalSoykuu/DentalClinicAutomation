using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class EmployeeTypeContract
    {
        public int EmployeeTypeId { get; set; }
        public string TypeName { get; set; }
        public int Status { get; set; }
        public DateTime? InsertDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }
}
