using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CustomsRegime : CommonCat
    {
        public CustomsRegime()
        {
            this.CustomerShipTo = new HashSet<CustomerShipTo>();
        }
        public virtual ICollection<CustomerShipTo> CustomerShipTo { get; set; }
        
        public virtual Company Company { get; set; }
    }
}
