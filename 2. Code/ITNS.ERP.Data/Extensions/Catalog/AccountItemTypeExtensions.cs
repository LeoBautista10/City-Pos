using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class AccountItemTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<AccountItemType> _AccountItemTypeRepository, string Code, int? ItemId)
        {
            bool _codeExists = false;
            _codeExists = _AccountItemTypeRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (ItemId == null || a.Id != ItemId)
                );

            return _codeExists;
        }

        public static IQueryable<AccountItemType> GetItems(
            this IEntityBaseRepository<AccountItemType> _AccountItemTypeRepository
            , int CompanyId
            )
        {
            return _AccountItemTypeRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                );
        }

    }
}
