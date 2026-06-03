using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
   public static class UnitOfMeasureConversionsExtensions
    {
        public static decimal GetEquivalentUMConversions(this IEntityBaseRepository<UnitOfMeasureConversion> MeasurementUnitRepository,int BaseUM, int UMConvert)
        {
            return MeasurementUnitRepository.GetSingle(a => a.UM_Base_UnitOfMeasureId_FK == BaseUM && a.UM_Convert_UnitOfMeasureId_FK == UMConvert).Equivalent;
        }

        public static decimal GetEquivalentUMConversions(this IEntityBaseRepository<UnitOfMeasureConversion> MeasurementUnitRepository, int BaseUM, int UMConvert, int ItemId)
        {
            if (MeasurementUnitRepository.FindBy(a => a.UnitOfMeasureConversionByItem.Cat_ItemId_FK == ItemId).Any())
            {
                var Conversion = MeasurementUnitRepository.FindBy(a => a.UnitOfMeasureConversionByItem.Cat_ItemId_FK == ItemId && a.UM_Base_UnitOfMeasureId_FK == BaseUM && a.UM_Convert_UnitOfMeasureId_FK == UMConvert)
                                                          .AsNoTracking()
                                                          .FirstOrDefault();

                if (Conversion != null)
                    return Conversion.Equivalent;
                

            }

            return MeasurementUnitRepository.GetSingle(a => a.UM_Base_UnitOfMeasureId_FK == BaseUM && a.UM_Convert_UnitOfMeasureId_FK == UMConvert).Equivalent;
        }

        public static int GetUMConversions_Id(this IEntityBaseRepository<UnitOfMeasureConversion> MeasurementUnitRepository, int BaseUM, int UMConvert)
        {
            return MeasurementUnitRepository.GetSingle(a => a.UM_Base_UnitOfMeasureId_FK == BaseUM && a.UM_Convert_UnitOfMeasureId_FK == UMConvert).Id;
        }
    }
}
