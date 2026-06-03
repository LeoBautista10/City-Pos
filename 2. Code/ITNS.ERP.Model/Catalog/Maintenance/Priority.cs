using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Priority : CommonTableTrackingWithId
    {
        public Priority() 
        {
            this.Maintenance = new HashSet<Maintenance>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public bool Active { get; set; }
        public virtual Company Company { get; set; }

        public virtual ICollection<Maintenance> Maintenance { get; set; }
    }
}
