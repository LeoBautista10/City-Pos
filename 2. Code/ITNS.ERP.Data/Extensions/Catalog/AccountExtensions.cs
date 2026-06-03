using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class AccountExtensions
    {
        public static bool AccountExists(this IEntityBaseRepository<Account> _AccountRepository, string Account, int? ItemId, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _AccountRepository.GetAll()
                .Any(a =>
                    a.Cat_CompanyId_FK== CompanyId
                    && a.Position1.Trim() + a.Position2.Trim() + a.Position3.Trim() + a.Position4.Trim() == Account
                    && (ItemId == null || a.Id != ItemId)
                );

            return _codeExists;
        }

        public static IQueryable<Account> GetItems(
            this IEntityBaseRepository<Account> _AccountRepository
            , int CompanyId
            , int? AccountType
            )
        {
            return _AccountRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId 
                );
        }

    }
}
