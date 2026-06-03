using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class  ProviderExtensions
    {

        public static int NextCode(this IEntityBaseRepository<Provider> _ProviderRepository, int CompanyId)
        {

            if (_ProviderRepository.GetAll().Any())
                return _ProviderRepository.GetAll().Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1;
            else
                return 1;
        }
        public static bool CodeExists(this IEntityBaseRepository<Provider> providerRepository, string Code, int? providerID,int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = providerRepository.GetAll()
                .Any(a => 
                    a.Code == Code
                    && (providerID == null || a.Id != providerID)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }

        public static bool RfCcExists(this IEntityBaseRepository<Provider> ProviderRepository, string RFC, int? ProviderID, int CompanyId)
        {
            bool _rfcExists = false;

            _rfcExists = ProviderRepository.GetAll()
                .Any(a => 
                    a.RFC == RFC
                    && (ProviderID == null || a.Id != ProviderID)
                    && a.Cat_CompanyId_FK==CompanyId
                );

            return _rfcExists;
        }

        public static IEnumerable<Provider> GetProvider(
           this IEntityBaseRepository<Provider> _C
          , int UserId
          , bool Admin
          , int CompanyId
           )
        {
            if (Admin)
                return _C.GetAll().Where(a=>a.Cat_CompanyId_FK == CompanyId);
            else
                return _C.FindBy(a => a.Admin_UserManagerId_FK == UserId);

        }
    }
}
