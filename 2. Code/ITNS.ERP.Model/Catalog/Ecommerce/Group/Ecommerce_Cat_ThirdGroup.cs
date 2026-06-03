using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_Cat_ThirdGroup : CommonCat 
    {
        public Ecommerce_Cat_ThirdGroup()
        {
            this.Ecommerce_Cat_Article = new HashSet<Ecommerce_Cat_Article>();
        }
        public int Ecommerce_Cat_SubGroupId_FK { get; set; }
        public virtual Ecommerce_Cat_SubGroup Ecommerce_Cat_SubGroup { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Ecommerce_Cat_Article> Ecommerce_Cat_Article { get; set; }
    }
}
