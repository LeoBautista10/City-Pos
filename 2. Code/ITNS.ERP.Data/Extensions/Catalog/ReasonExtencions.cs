using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class ReasonExtencions
    {

        public static bool CodeExists(this IEntityBaseRepository<Reason> incotermRepository, string Code, int? ID, int CompanyId, int Group)
        {
            bool _codeExists = false;

            _codeExists = incotermRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId &&a.Group== Group && (ID == null || a.Id != ID));

            return _codeExists;
        }
    }
}
