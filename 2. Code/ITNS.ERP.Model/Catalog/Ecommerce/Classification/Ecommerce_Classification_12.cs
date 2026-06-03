using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_Classification_12 : CommonCat
    {
        public Ecommerce_Classification_12()
        {
            this.Ecommerce_Cat_Article = new HashSet<Ecommerce_Cat_Article>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<Ecommerce_Cat_Article> Ecommerce_Cat_Article { get; set; }

    }
}
