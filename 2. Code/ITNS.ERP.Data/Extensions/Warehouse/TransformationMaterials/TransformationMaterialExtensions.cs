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
  public static class TransformationMaterialExtensions
    {

        public static int NextFolio(this IEntityBaseRepository<TransformationMaterial> _TransformationMaterialRepository,
  IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _TransformationMaterialRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).ConvertMP;
            else
                return CurrentFolio + 1;
        }


        public static IEnumerable<TransformationMaterial> GetTransformationMaterial(
           this IEntityBaseRepository<TransformationMaterial> _TransformationMaterialRepository
           , int CompanyId
           , DateTime DateStart
           , DateTime DateEnd,
           int? cmbWarehouse

           )
        {



            var Result = _TransformationMaterialRepository.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && a.Created_Date >= DateStart
                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                && (cmbWarehouse == null || a.WarehouseId_FK == cmbWarehouse)
                 );

            return Result;
        }
    }
}
