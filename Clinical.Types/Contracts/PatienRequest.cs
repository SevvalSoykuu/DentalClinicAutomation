using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class PatienRequest
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public bool CheckDateFilter { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }

    }
}
