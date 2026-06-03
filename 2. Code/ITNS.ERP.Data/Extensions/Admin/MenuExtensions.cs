using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class MenuExtensions
    {
        public static bool NameExists(this IEntityBaseRepository<Menu> _MenuRepository, string Name, int? Id)
        {
            bool _alreadyExists = false;

            _alreadyExists = _MenuRepository.GetAll()
                .Any(a => a.Es_mx == Name && (Id == null || a.Id != Id));

            return _alreadyExists;
        }

    }
}
