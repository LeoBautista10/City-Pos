using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Retail
{
  public static  class RetailCustomerTagExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<RetailCustomerTags> _RetailCustomerTagsRepository, string Code, int? Id, int CompanyId, bool IsTelcel)
        {

            return _RetailCustomerTagsRepository.GetAll()
                  .Any(a => a.Tag == Code && a.IsTelcel==IsTelcel && a.Customer.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
