using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
   public static class DevicesExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<CompanyDevices> _DeviceRepository, string Code, int? Id, int CompanyId)
        {

          return   _DeviceRepository.GetAll()
                .Any(a => a.Code == Code && a.CompanyId_FK == CompanyId && (Id == null || a.Id != Id));   
        }
    }
}
