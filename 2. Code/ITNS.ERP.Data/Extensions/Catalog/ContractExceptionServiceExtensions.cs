using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class ContractExceptionServiceExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<ContractExceptionService> _ContractExceptionServiceRepository, string Code, int? Id, int CompanyId)
        {

            return _ContractExceptionServiceRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
