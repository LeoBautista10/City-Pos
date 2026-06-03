using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class User_Type
    {
        public User_Type()
        {
            this.User = new HashSet<User>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<User> User { get; set; }
    }
}