using System;

namespace ITNS.ERP.Model
{
    public class UserGroup
    {
        public UserGroup() { }
        public int Admin_UserId_FK { get; set; }
        public int Tb_Cat_GroupId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public virtual User User { get; set; }
        public virtual Group Group { get; set; }
    }
}
