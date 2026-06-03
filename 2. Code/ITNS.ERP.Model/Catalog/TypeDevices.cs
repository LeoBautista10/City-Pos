using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TypeDevices : CommonCat
    {
        public TypeDevices()
        {
            this.CompanyDevices = new HashSet<CompanyDevices>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<CompanyDevices> CompanyDevices { get; set; }
    }
}
