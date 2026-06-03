using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;
using ITNS.ERP.Model.Catalog;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class TypeMaintenanceExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<TypeMaintenance> TypeMaintenanceRepository, string Code, int? TypeId)
        {
            bool _CodeExists = false;

            _CodeExists = TypeMaintenanceRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _CodeExists;
        }


    }
}





