using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Process : CommonCat
    {
        public Process()
        {
            this.Machine = new HashSet<Machine>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<Machine> Machine { get; set; }
    }
}
