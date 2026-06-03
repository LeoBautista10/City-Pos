using System;

namespace ITNS.ERP.Model
{
    public class RoleMenu
    {
        public RoleMenu() { }

        public int Admin_RoleId_FK { get; set; }
        public int Admin_MenuId_FK { get; set; }
        public bool Write { get; set; }
        public bool Edit { get; set; }
        public bool Detail { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual Roles Roles { get; set; }
        public virtual Menu Menu { get; set; }
    }
}
