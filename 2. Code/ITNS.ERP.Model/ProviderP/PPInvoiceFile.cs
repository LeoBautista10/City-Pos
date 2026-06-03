using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPInvoiceFile : CommonTableTrackingWithId
    {
        public PPInvoiceFile()
        { }

        public int PP_InvoiceId_FK { get; set; }
        public string Name { get; set; }

        public virtual PPInvoice PPInvoice { get; set; }
    }
}
