using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class DivisionExtensions
    {

        public static bool CodeExists(this IEntityBaseRepository<Division> incotermRepository, string Code, int? ID, int CompanyId )
        {
            bool _codeExists = false;

            _codeExists = incotermRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (ID == null || a.Id != ID));

            return _codeExists;
        }
    }
}
