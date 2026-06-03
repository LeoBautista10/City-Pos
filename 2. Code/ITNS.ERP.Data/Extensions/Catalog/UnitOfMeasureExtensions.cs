using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions
{
   public static class UnitOfMeasureExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<UnitOfMeasure> MeasurementUnitRepository, string Code, int? MeasurementUnitID)
        {
            bool _codeExists = false;

            _codeExists = MeasurementUnitRepository.GetAll()
                .Any(a => a.Code == Code && (MeasurementUnitID == null || a.Id != MeasurementUnitID));

            return _codeExists;
        }
    }
}
