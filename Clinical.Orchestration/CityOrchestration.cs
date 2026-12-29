using Clinical.Business;
using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Orchestration
{
    public class CityOrchestration
    {
        private CityBusiness _CityBusiness = new CityBusiness();
        public List<CityContract> GetActiveCities()
        {
            return _CityBusiness.GetCityByColumn(1);
        }
    }
}
