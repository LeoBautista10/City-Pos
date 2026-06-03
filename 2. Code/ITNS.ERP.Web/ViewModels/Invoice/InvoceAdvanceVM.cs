using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoceAdvanceVM
    {
        public InvoceAdvanceVM()
        { 
        }
         
        public int AdvanceList { get; set; }
        public int InvoiceList { get; set; }
        public int? CustomerId { get; set; }  
        public decimal TotalA { get; set; }
    }
}