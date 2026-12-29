using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinical.Types.Contracts;
using Clinical.Business;

namespace Clinical.Orchestration
{
    public class ServicesOrchestration
    {
        private ServicesBusiness _serviceBusiness = new ServicesBusiness();

        public List<ServicesContract> GetServicesByColumn(ServicesRequest filter)
        {
            if (filter == null)
                filter = new ServicesRequest();
            return _serviceBusiness.GetServiceByColumn(filter);
        }
        public ServicesContract GetServiceById(int ServiceId)
        {
            return _serviceBusiness.GetServiceById(ServiceId);
        }
        public void Insert(ServicesContract service)
        {
            _serviceBusiness.Insert(service);
        }
        public void Update(ServicesContract service)
        {
            if (service.ServiceId <= 0) throw new ArgumentException("Lütfen bir hizmet seçiniz.");
            _serviceBusiness.Update(service);
        }
        public void Delete(int serviceId)
        {
            _serviceBusiness.Delete(serviceId);
        }
    }
}
