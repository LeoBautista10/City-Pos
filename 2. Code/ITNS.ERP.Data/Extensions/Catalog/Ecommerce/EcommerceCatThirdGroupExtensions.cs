using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class EcommerceCatThirdGroupExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Ecommerce_Cat_ThirdGroup> data, string Code, int? Id, int CompanyId, int? GroupId, int? SubGroupId)
        {
            bool _codeExists = false;

            _codeExists = data.GetAll()
                .Any(a => a.Code == Code &&
                (GroupId == null || a.Ecommerce_Cat_SubGroup.Ecommerce_Cat_GroupId_FK == GroupId) &&
                (SubGroupId == null || a.Ecommerce_Cat_SubGroupId_FK == SubGroupId)
                && (Id == null || a.Id != Id)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}
