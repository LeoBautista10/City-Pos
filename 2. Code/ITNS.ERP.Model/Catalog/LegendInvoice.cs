using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LegendInvoice: CommonCat
    {
        public LegendInvoice()
        {
            this.CustomerShipTo = new HashSet<CustomerShipTo>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
        }
        
        public string TaxProvision  { get; set; }//DisposicionFiscal
        public string Rule { get; set; }//Norma

        public virtual Company Company { get; set; }
        public virtual ICollection<CustomerShipTo> CustomerShipTo { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
    }
}
