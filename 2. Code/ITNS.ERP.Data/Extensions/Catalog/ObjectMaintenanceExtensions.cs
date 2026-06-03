using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;
using ITNS.ERP.Model.Catalog;



namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class ObjectMaintenanceExtensions
    {

        public static bool CodeExists(this IEntityBaseRepository<ObjectMaintenance> ObjectMaintenanceRepository, string Code, int? ObjectMaintenanceId)
        {
            bool _CodeExists = false;

            _CodeExists = ObjectMaintenanceRepository.GetAll()
                .Any(a => a.Code == Code && (ObjectMaintenanceId == null || a.Id != ObjectMaintenanceId));

            return _CodeExists;
        }

    }

}
