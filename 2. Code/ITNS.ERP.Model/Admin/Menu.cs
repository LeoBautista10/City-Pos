using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Menu : CommonTableTrackingWithId
    {
        public Menu()
        {
            this.ChildrenMenu = new HashSet<Menu>();
            this.RoleMenu = new HashSet<RoleMenu>();
        }

        public string Icon { get; set; }
        public string Url { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }
        public string Es_mx { get; set; }
        public string En_us { get; set; }

        public virtual ICollection<Menu> ChildrenMenu { get; set; }
        public virtual Menu ParentMenu { get; set; }
        public virtual ICollection<RoleMenu> RoleMenu { get; set; }
    }
}
