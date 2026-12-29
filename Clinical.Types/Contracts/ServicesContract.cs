using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class ServicesContract
    {
        public int ServiceId { get; set; }
        public string Description { get; set; }
        public  int ServiceTypeId { get; set; }
        public Decimal? Fee { get; set; }
        public DateTime? InsertDateTime { get; set; }   
        public DateTime? UpdateDateTime { get; set; }

    }
}
