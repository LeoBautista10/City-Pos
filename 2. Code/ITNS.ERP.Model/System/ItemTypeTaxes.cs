using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ItemTypeTaxes : CommonTableTrackingWithId
    {
        public ItemTypeTaxes()
        {
            this.Article = new HashSet<Article>();
            
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

       public virtual ICollection<Article> Article { get; set; }


    }
}
