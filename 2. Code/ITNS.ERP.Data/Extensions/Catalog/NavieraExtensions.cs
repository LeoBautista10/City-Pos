using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static   class NavieraExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Naviera> _NavieraRepository, string Name, int? Id, int CompanyId)
        {
            bool _codeExists = false;
            _codeExists = _NavieraRepository.GetAll()
                .Any(a =>
                    a.Name == Name
                    && (Id == null || a.Id != Id)
                    && a.Cat_CompanyId_FK == CompanyId
                );

            return _codeExists;
        }
    }
}
