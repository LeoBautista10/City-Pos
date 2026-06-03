using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class BuyersExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Buyers> _Buyerspository, string Code, int? Id, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _Buyerspository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (Id == null || a.Id != Id)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }
    }
}
