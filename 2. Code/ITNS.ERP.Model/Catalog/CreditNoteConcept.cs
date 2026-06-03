using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CreditNoteConcept : CommonCat
    {
        public CreditNoteConcept()
        {
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
        }
          
        public virtual Company Company { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
    }
}
