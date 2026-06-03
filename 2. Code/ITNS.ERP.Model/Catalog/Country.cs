using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Country : CommonTableTrackingWithId
   {
        public Country()
        {
            this.State = new HashSet<State>();
            this.CFDI_InvoiceTransferInformation_Locations = new HashSet<CFDI_InvoiceTransferInformation_Locations>();
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
             
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<State> State { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Locations> CFDI_InvoiceTransferInformation_Locations { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
      
    }
}
