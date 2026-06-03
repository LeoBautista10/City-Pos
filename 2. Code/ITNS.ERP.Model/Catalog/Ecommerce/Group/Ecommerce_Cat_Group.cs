using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_Cat_Group : CommonCat
    {
        public Ecommerce_Cat_Group()
        {
            this.Ecommerce_Cat_SubGroup = new HashSet<Ecommerce_Cat_SubGroup>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Ecommerce_Cat_SubGroup> Ecommerce_Cat_SubGroup { get; set; }
        
    }
    
}
