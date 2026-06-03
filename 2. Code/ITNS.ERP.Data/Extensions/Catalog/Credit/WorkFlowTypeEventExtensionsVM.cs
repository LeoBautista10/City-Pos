using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Credit
{
    public static class WorkFlowTypeEventExtensionsVM
    {
        public static bool CodeExists(this IEntityBaseRepository<Cre_WorkFlow_TypeEvent> _Cre_WorkFlowTypeEvemtRepository, string Code, int? Id, int CompanyId)
        {

            return _Cre_WorkFlowTypeEvemtRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
