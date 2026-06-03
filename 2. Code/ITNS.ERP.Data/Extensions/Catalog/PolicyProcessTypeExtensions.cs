using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions.Catalog
{
public static  class PolicyProcessTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository, int Code, int? ItemId, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _PolicyProcessTypeRepository.GetAll()
                .Any(a =>
                    a.Code == Code
                    && (ItemId == null || a.Id != ItemId)
                    && a.SyncPOL.Where(b => b.Cat_CompanyId_FK == CompanyId).Any()
                );

            return _codeExists;
        }

    }
}
