using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{

    public class CreditReciboCompraVM
    {
        public string CreditoId { get; set; }
        public string HtmlContent { get; set; }
        public PDFResult PDFResult { get; set; }

    }
    


    
}