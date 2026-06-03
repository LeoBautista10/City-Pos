using ITNS.ERP.Data.Repositories; 
using System.Linq; 

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class Pol_DiarioExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Pol_Diario> classificationRepository, string Code, int? TypeId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = classificationRepository.GetAll()
                .Any(a => a.Code == Code
                && (TypeId == null || a.Id != TypeId)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}
