using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Admin
{
    public static class RolesByTimeExtensions
    {

        public static bool RolExists(this IEntityBaseRepository<RolesByTime> _RolesByTimeRepository, int RolesId)
        {
            return _RolesByTimeRepository.GetAll()
                       .Any(a => a.RolesId_Fk == RolesId);
        }
    }
}
