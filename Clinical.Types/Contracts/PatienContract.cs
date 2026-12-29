using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Types.Contracts
{
    public class PatienContract
    {
        public int PatienId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime? BirthDay { get; set; }
        public string Phone { get; set; }
        public string Adress { get; set; }
        public DateTime? InsertDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public string CityName { get; set; }
        public string DistrictName { get; set; }
        [Browsable(false)]
        public int? CityId { get; set; }
        [Browsable(false)]
        public int? DistrictId { get; set; }
        [Browsable(false)]
        public int? Status { get; set; }
    }
}
