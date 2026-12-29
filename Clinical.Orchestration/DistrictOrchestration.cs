using Clinical.Business;
using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Orchestration
{
    public class DistrictOrchestration
    {
        private DistrictBusiness _DistrictBusiness = new DistrictBusiness();
        public List<DistrictContract> GetActiveDistricts(int CityId)
        {
            return _DistrictBusiness.GetDistrictByColumn(CityId,1);
        }
    }
}
