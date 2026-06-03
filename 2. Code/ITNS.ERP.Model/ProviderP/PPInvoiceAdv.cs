using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PPInvoiceAdv: CommonTableTracking
    {
        public PPInvoiceAdv()
        { }

        public int PP_Invoice_ADV_Id_FK { get; set; }
        public int PP_Invoice_THI_Id_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; }

        public virtual PPInvoice PPInvoiceAdvance { get; set; }
        public virtual PPInvoice PPInvoiceThird { get; set; }
    }
}

