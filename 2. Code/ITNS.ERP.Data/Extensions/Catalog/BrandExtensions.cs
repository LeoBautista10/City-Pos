using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model; 
using System.Linq; 

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class BrandExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Brand> _BrandRepository, string Name, int? Id, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _BrandRepository.GetAll()
                .Any(a =>
                    a.Name == Name
                    && (Id == null || a.Id != Id)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }
    }
}
