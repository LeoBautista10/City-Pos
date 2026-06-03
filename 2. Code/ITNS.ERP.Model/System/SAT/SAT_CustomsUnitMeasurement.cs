using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SAT_CustomsUnitMeasurement : CommonTableTrackingWithId
    {
        public SAT_CustomsUnitMeasurement()
        {
            this.Article = new HashSet<Article>();
        }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<Article> Article { get; set; }
    }
}
