using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_Cat_SubGroup : CommonCat
    {

        public Ecommerce_Cat_SubGroup()
        {
            this.Ecommerce_Cat_ThirdGroup = new HashSet<Ecommerce_Cat_ThirdGroup>();
            this.Ecommerce_Cat_Article = new HashSet<Ecommerce_Cat_Article>();
        }
        public int Ecommerce_Cat_GroupId_FK { get; set; }
        public virtual Ecommerce_Cat_Group Ecommerce_Cat_Group { get; set; }
        public virtual ICollection<Ecommerce_Cat_ThirdGroup> Ecommerce_Cat_ThirdGroup { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Ecommerce_Cat_Article> Ecommerce_Cat_Article { get; set; }
    }
}
