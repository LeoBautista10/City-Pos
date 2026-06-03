using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class RolesExtensions
    {
        public static bool RolNameExists(this IEntityBaseRepository<Roles> _RolesRepository, string Name, int? ID, int? CompanyId)
        {
            bool _RolNameExists = false;

        

            _RolNameExists = _RolesRepository.GetAll()
               .Any(a => a.Name == Name && a.System && a.CompanyId_FK==null && (ID == null || a.Id != ID));

           

            if (_RolNameExists)
                return _RolNameExists;

            _RolNameExists = _RolesRepository.GetAll()
               .Any(a => a.Name == Name && a.CompanyId_FK == CompanyId && (ID == null || a.Id != ID));

            return _RolNameExists;
        }
    }
}
