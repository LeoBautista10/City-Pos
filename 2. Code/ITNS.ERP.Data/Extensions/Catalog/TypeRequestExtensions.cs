using System.Linq;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model.Catalog;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class TypeRequestExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<TypeRequest> TypeRequestRepository, string Code, int? TypeId)
        {
            bool _CodeExists = false;

            _CodeExists = TypeRequestRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _CodeExists;
        }
    }
}
