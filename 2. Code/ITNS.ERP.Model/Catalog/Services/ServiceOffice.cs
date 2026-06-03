using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ServiceOffice : CommonCat
    {
        public ServiceOffice()
        {
            this.Technical = new HashSet<Technical>();
        }
        public bool ItsABreathalyzererty { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Technical> Technical { get; set; }
    }
}
