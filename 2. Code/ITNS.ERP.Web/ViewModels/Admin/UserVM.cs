using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;


namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class UserVM
    {
        public List<string> Users { get; set; }
        public string Role { get; set; }

        public UserVM(Roles u, int? UserId)
        {
            this.Role = u.Name;
            List<string> users = new List<string>();

            if (u.UserRole != null)
            {
                foreach (var item in u.UserRole.Where(a=>(UserId==null|| a.Admin_UserId_FK==UserId) 
                && a.User.Locked == false)) 
                    users.Add(item.User.FullName);
            }
            this.Users = users;
        }

        public UserVM() { }
    }
}