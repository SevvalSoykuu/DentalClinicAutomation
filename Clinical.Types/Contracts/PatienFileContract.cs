using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class PatienFileContract
    {
        public int? PatienFileId { get; set; }
        public int? PatienId { get; set; }
        public DateTime? InsertDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string PatienName { get; set; }
    }
}
