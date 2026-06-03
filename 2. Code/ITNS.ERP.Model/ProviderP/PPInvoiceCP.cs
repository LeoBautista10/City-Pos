using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PPInvoiceCP
    {
        public PPInvoiceCP()
        { }

        public int PP_CP_InvoiceId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }  

        public virtual PPInvoice CP_PPInvoice { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}

