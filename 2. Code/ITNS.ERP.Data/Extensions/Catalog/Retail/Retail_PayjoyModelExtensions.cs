using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class Retail_PayjoyModelExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Retail_PayjoyModel> _Retail_PayjoyModelRepository, string Code, int? Id, int CompanyId)
        {

            return _Retail_PayjoyModelRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
