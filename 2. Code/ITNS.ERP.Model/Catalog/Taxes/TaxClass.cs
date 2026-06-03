using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TaxClass: CommonTableTrackingWithId
    {
        public TaxClass()
        {
            this.ValueTaxes = new HashSet<ValueTaxes>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        
        public virtual ICollection<ValueTaxes> ValueTaxes { get; set; }
    }
}
