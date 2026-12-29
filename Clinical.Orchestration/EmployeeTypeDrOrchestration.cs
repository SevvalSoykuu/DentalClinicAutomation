using Clinical.Business;
using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Orchestration
{
    public class EmployeeTypeDrOrchestration
    {
        EmployeeTypeDrBusiness _EmpTypeBusiness = new EmployeeTypeDrBusiness();
        public List<EmployeeTypeDrContract> GetEmployeeTypeList()
        {
           return _EmpTypeBusiness.GetDentistList();
        }
    }
}
