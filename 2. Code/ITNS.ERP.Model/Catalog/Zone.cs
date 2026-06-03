using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Zone : CommonCat
    {
        public Zone()
        {
            this.Warehouse = new HashSet<Warehouse>();
            this.User = new HashSet<User>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
