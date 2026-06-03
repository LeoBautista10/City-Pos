using ITNS.ERP.Data.Repositories;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class TaxClassExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.TaxClass> TaxClassRepository, string Code, int? TypeId)
        {
            bool _codeExists = false;

            _codeExists = TaxClassRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _codeExists;
        }
    }
}
