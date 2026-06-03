using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class EcommerceCatSubGroupExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Ecommerce_Cat_SubGroup> data, string Code, int? Id, int CompanyId, int? GroupId)
        {
            bool _codeExists = false;

            _codeExists = data.GetAll()
                .Any(a =>
                 a.Code == Code &&
                 a.Ecommerce_Cat_GroupId_FK == GroupId &&
                 a.Cat_CompanyId_FK == CompanyId &&
                 (Id == null || a.Id != Id)
                    );

            return _codeExists;
        }
    }
}
