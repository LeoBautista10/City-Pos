using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_re_Invoice_Item
    {
        public Trav_re_Invoice_Item() { } 
        public int Trav_InvoiceId_FK { get; set; }
        public int Trav_ItemId_FK { get; set; } 
        public decimal Total { get; set; }

        public virtual Trav_Invoice Trav_Invoice { get; set; }
        public virtual Trav_Item Trav_Item { get; set; }
    }
}
