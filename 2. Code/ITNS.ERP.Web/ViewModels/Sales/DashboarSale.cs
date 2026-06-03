using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class DashboarSale
    {
        public decimal LastMounth { get; set; }
        public decimal ActualMounth { get; set; }
        public decimal InvoiceTotal { get; set; }

        public decimal T_PorResult { get; set; }
        public decimal T_Amount { get; set; }
        public decimal T_ImpAmount { get; set; }
        public decimal T_ExpAmount { get; set; }
        public decimal T_InvoiceQty { get; set; }


        public decimal A_PorResult { get; set; }
        public decimal A_Amount { get; set; }
        public decimal A_ImpAmount { get; set; }
        public decimal A_ExpAmount { get; set; }
        public decimal A_InvoiceQty { get; set; }


        public decimal M_PorResult { get; set; }
        public decimal M_Amount { get; set; }
        public decimal M_ImpAmount { get; set; }
        public decimal M_ExpAmount { get; set; }
        public decimal M_InvoiceQty { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime StartLM { get; set; }

        public string StartMName { get; set; }
        public string EndMName { get; set; }
        public string StartLMMName { get; set; }

        public decimal Invoice { get; set; }
        public decimal CreditNote { get; set; }
        public decimal InvoiceCancel { get; set; }


        

        public DashboarSale() { }

    }
}