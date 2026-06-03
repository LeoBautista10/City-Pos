using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Roles
    {
        public Roles()
        {
            this.UserRole = new HashSet<UserRole>();
            this.RoleMenu = new HashSet<RoleMenu>();
            this.WarehouseRolesInCharge = new HashSet<WarehouseRolesInCharge>();
            this.RolesByTime = new HashSet<RolesByTime>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public bool System { get; set; }
        public int? CompanyId_FK { get; set; }
        public string Observation { get; set; }

        public virtual ICollection<UserRole> UserRole { get; set; }
        public virtual ICollection<RoleMenu> RoleMenu { get; set; }
        public virtual ICollection<WarehouseRolesInCharge> WarehouseRolesInCharge { get; set; }
        public virtual ICollection<RolesByTime> RolesByTime { get; set; }
        public virtual Company Company { get; set; }
    }
}
