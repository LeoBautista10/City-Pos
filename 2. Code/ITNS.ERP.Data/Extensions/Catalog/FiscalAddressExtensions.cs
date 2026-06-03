using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class FiscalAddressExtensions
    {

        public static bool RFCExists(this IEntityBaseRepository<FiscalAddress> _FiscalAddressRepository, string RFC, int? Id, int CompanyId)
        {

            return _FiscalAddressRepository.GetAll()
                  .Any(a => a.RFC == RFC && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }

    }
}
