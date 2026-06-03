using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.RequestQuotations
{
    public static class PPAPExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<RQ_PPAP> _PPAPRepository, string Code, int? Id, int CompanyId)
        {

            return _PPAPRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
