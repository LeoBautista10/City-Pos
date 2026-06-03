using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Retail_PayjoyModel : CommonCat
    {
        public virtual Company Company { get; set; }
 
        public Retail_PayjoyModel()
        {
            this.Retail_Article_PayjoyModel = new HashSet<Retail_Article_PayjoyModel>();

        }
        public virtual ICollection<Retail_Article_PayjoyModel> Retail_Article_PayjoyModel { get; set; }

    }
}
