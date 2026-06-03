using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class ProcessExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Process> _ProcessRepository, string Code, int? ItemId, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _ProcessRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (ItemId == null || a.Id != ItemId)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static IQueryable<Process> GetItems(
            this IEntityBaseRepository<Process> _ProcessRepository
            , int CompanyId
            , int? AccountItemType
            )
        {
            return _ProcessRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                );
        }

    }
}
