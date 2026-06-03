using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class MachineExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Machine> _MachineRepository, string Code, int? ItemId, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _MachineRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (ItemId == null || a.Id != ItemId)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static IQueryable<Machine> GetItems(
            this IEntityBaseRepository<Machine> _MachineRepository
            , int CompanyId
            , int? AccountItemType
            )
        {
            return _MachineRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                );
        }

    }
}
