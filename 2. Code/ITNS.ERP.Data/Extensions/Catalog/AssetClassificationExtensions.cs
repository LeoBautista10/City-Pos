using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class AssetClassificationExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.AssetClassification> AssetClassificationRepository, string Code, int? TypeId)
        {
            bool _codeExists = false;

            _codeExists = AssetClassificationRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _codeExists;
        }
    }
}

