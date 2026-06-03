using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Complement : CommonTableTracking
    {
        public Complement() { }

        public int RE_ReceptionId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; } 

        public virtual Reception Reception { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
