using ITNS.ERP.Data.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Assets
{
    public static class AssetsExtensions
    {
        public static IQueryable<Model.Assets> FindTagsDataByListTags(
            this IEntityBaseRepository<Model.Assets> _AssetsRepository,
            int CompanyId,
            List<string> ListAssets
            )
        {
            return _AssetsRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && ListAssets.Contains(a.LabelNumber));
        }
    }
}
