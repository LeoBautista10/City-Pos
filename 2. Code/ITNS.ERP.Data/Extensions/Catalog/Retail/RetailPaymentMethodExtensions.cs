using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Retail
{
   public static class RetailPaymentMethodExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository, string Code, int? Id, int CompanyId)
        {

            return _RetailPaymentMethodRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
