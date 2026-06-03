using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class UserExtensions
    {
        public static bool UserNameExists(this IEntityBaseRepository<User> _UserRepository, string UserName, int? Id)
        {
            bool _userNameExists = false;

            _userNameExists = _UserRepository.GetAll()
                .Any(a => a.UserName == UserName && (Id == null || a.Id != Id));

            return _userNameExists;
        }

        public static int GetDefaultWarehouseForUser(this IEntityBaseRepository<User> _UserRepository, int Id)
        {
            return 0;// _UserRepository.GetSingle(a => a.Id == Id).WHS_WarehouseId_FK;
        }
    }
}
