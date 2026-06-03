using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CompanyStructureExtensions
    {
        public static IEnumerable<int> GetDepartmentOwnerByUser(this IEntityBaseRepository<CompanyStructure> _CompanyStructureRepository, int UserId)
        {
            return _CompanyStructureRepository.FindBy(a => a.Admin_UserId_FK == UserId).Select(a => a.Cat_DepartmentId_FK);
        }

        public static bool CodeAutogenerateCustomer(this IEntityBaseRepository<Company> _Company, int CompanyId)
        {
            return _Company.GetSingle(a => a.Id == CompanyId).CompanySystemAlteration.AutogenerateFolio_Customer;
        }

        public static bool CodeAutogenerateProvider(this IEntityBaseRepository<Company> _Company, int CompanyId)
        {
            return _Company.GetSingle(a => a.Id == CompanyId).CompanySystemAlteration.AutogenerateFolio_Customer;
        }
    }
}
