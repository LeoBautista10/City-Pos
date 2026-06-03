using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class SellerExtensions
    {
        public static IEnumerable<User> GetSellers(
            this IEntityBaseRepository<User> userRepository,
            bool isAdmin,
            Plaza plaza)
        {
            if (isAdmin)
            {
                return userRepository.FindBy(u =>
                    u.UserRole.Any(r => ((r.Role.Name == "POS_Vendedor" || r.Role.Name == "CKT_Vendedor" || r.Role.Name == "CKT_Prospectador") && !u.Locked && !u.UserBranch) ));
            }
            else if (plaza != null)
            {
                return plaza.User
                    .Where(u => (u.UserRole.Any(r => (r.Role.Name == "POS_Vendedor" || r.Role.Name == "CKT_Vendedor" || r.Role.Name == "CKT_Prospectador") && !u.Locked && !u.UserBranch)));
            }

            return Enumerable.Empty<User>();
        }
    }

}
