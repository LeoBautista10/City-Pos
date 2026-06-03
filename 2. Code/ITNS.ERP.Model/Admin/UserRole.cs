namespace ITNS.ERP.Model
{
    public class UserRole
    {
        public UserRole() { }

        public int Admin_UserId_FK { get; set; }
        public int Admin_RoleId_FK { get; set; }


        public virtual User User {get; set;}
        public virtual Roles Role { get; set; }
    }
}
