using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Asset
{
    public static class TypeOfAssetDisposalExtensions
    {

        public static bool CodeExists(this IEntityBaseRepository<TypeOfAssetDisposal> _TypeOfAssetDisposalRepository, string Code, int? Id, int CompanyId)
        {

            return _TypeOfAssetDisposalRepository.GetAll()
                  .Any(a => a.Code == Code  && (Id == null || a.Id != Id));
        }

    }
}
