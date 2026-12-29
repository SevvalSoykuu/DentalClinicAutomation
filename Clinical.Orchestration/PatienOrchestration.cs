using Clinical.Business;
using Clinical.Types.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinical.Orchestration
{
    public class PatienOrchestration
    {
        private PatienBusiness _PatienBusiness = new PatienBusiness();
        private void Validate(PatienContract p)
        {
            if(p.DistrictId <=0) throw new ArgumentException("Lütfen bir ilçe seçiniz.");
            if(p.CityId<=0) throw new ArgumentException("Lütfen bir şehir seçiniz.");
            if(p.BirthDay == null) throw new ArgumentException("Lütfen doğum tarihi giriniz.");
            if(p.Adress== null) throw new ArgumentException("Lütfen adres giriniz.");
            if(p.Name == null) throw new ArgumentException("Lütfen isim giriniz.");
            if(p.Surname == null) throw new ArgumentException("Lütfen soyisim giriniz.");
        }
        private void ValidateId(int id, string Message)
        {
            if (id <= 0) throw new ArgumentException(Message);
        }
        public List<PatienContract> GetPatienList(PatienRequest filter)
        {
            if (filter == null)
                filter = new PatienRequest();
            return _PatienBusiness.GetPatienByColumn(filter);
        }

        public PatienContract GetPatienById(int PatienId)
        {
            ValidateId(PatienId, "Lütfen geçerli bir hasta seçiniz.");
            return _PatienBusiness.GetPatienById(PatienId);
        }

        public void Insert(PatienContract patien)
        {
            Validate(patien);
            _PatienBusiness.Insert(patien);
        }

        public void Update(PatienContract patien)
        {
            if (patien.PatienId <= 0) throw new ArgumentException("Lütfen bir hasta seçiniz.");
            Validate(patien);
            patien.UpdateDateTime = DateTime.Now;
            _PatienBusiness.Update(patien);
        }
        public void Delete(int PatienId)
        {
            ValidateId(PatienId, "Lütfen geçerli bir hasta seçiniz.");
            _PatienBusiness.Delete(PatienId);
        }

    }
}
