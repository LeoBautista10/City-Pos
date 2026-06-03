using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPInvoice_Return : CommonTableTrackingWithId
    {
        public PPInvoice_Return()
        {
            this.PPInvoice_ReturnItem = new HashSet<PPInvoice_ReturnItem>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }
        public int Folio { get; set; }
        public bool? Status { get; set; }


        public virtual Company Company { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
        public virtual ICollection<PPInvoice_ReturnItem> PPInvoice_ReturnItem { get; set; }
    }
}