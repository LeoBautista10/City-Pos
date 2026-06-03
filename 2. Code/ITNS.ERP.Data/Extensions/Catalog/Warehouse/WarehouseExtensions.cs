using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class WarehouseExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Warehouse> _WarehouseRepository, string Code, int? WarehouseId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = _WarehouseRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && a.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.Id != WarehouseId)
                );

            return _codeExists;
        }

        public static IQueryable<Warehouse> GetWarehouses(
            this IEntityBaseRepository<Warehouse> _WarehouseRepository
            ,int CompanyId
            ,int? TypeWarehouseId
            ,int? TypeProductId
            )
        {
            return _WarehouseRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (TypeWarehouseId == null || a.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (TypeProductId == null || a.WarehouseTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                );
        }

        public static IQueryable<Model.Warehouse> GetWarehouses(
      this IEntityBaseRepository<Model.Warehouse> _WarehouseRepository,
      int CompanyId,
      int? TypeWarehouse,
      int? Zone, int? Division,
      int? State, int? City,
      int? Plaza, int? BranchClassification,
      int? BranchType,
      bool IsMayoreo,
      bool? Active=null
  )
        {
            return _WarehouseRepository.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && (TypeWarehouse == null || a.Sys_TypeWarehouseId_FK == TypeWarehouse)
                && (Zone == null || a.Cat_ZoneId_FK == Zone)
                && (Division == null || a.Cat_DivisionId_FK == Division)
                && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                && (State == null || a.City.Cat_StateId_FK == State)
                && (City == null || a.Cat_CityId_FK == City)
                && (Active==null || a.Active==Active)
                && (BranchClassification == null
                    ? (IsMayoreo ? a.Cat_BranchClassificationId_FK == 6 : a.Cat_BranchClassificationId_FK != 6)
                    : a.Cat_BranchClassificationId_FK == BranchClassification)
                && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType)
            );
        }

    }
}
