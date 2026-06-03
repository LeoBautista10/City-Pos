using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Plaza : CommonCat
    {
        public Plaza()
        {
            this.User = new HashSet<User>();
            this.Warehouse = new HashSet<Warehouse>();
        }
        public string Legend { get; set; } 
        public virtual Company Company { get; set; } 
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
