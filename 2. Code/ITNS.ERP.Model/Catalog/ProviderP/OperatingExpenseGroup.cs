using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class OperatingExpenseGroup : CommonCat
    {
        public OperatingExpenseGroup()
        {
            this.PPInvoice = new HashSet<PPInvoice>();
            this.TypeInvoiceProvider = new HashSet<TypeInvoiceProvider>();
        }
        public virtual Company Company { get; set; }

        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<TypeInvoiceProvider> TypeInvoiceProvider { get; set; }
    }
}
