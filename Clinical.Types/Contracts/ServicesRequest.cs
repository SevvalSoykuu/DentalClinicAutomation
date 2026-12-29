using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class ServicesRequest
    {
        public bool checkDeleted {  get; set; }
        public bool checkServiceType { get; set; }
        public int ServiceTypeId { get; set; } 
    }
}
