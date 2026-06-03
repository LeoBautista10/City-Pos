using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class AccountTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<AccountType> _AccountTypeRepository, string Code, int? ItemId, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _AccountTypeRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (ItemId == null || a.Id != ItemId)
                    &&a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static IQueryable<AccountType> GetItems(
            this IEntityBaseRepository<AccountType> _AccountTypeRepository
            , int CompanyId
            , int? AccountItemType
            )
        {
            return _AccountTypeRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (AccountItemType == 0 || a.Cat_AccountItemTypeId_FK == AccountItemType)
                );
        }

    }
}
