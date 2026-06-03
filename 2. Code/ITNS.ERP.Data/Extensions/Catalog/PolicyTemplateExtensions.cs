using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;


namespace ITNS.ERP.Data.Extensions
{
   public static class PolicyTemplateExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<PolicyTemplate> PolicyTemplateRepository, string Code, int? Id, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = PolicyTemplateRepository.GetAll()
                .Any(a => a.Code == Code && (Id==null || a.Id != Id) && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}


