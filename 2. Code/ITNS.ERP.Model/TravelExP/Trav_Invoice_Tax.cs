using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Trav_Invoice_Tax
    {
        public int Id { get; set; }
        public int Trav_InvoiceId_FK { get; set; }
        public bool Retention { get; set; }
        public bool IVA { get; set; }
        public decimal Tasa { get; set; }
        public decimal Total { get; set; }
        public string TaxCodeSAT { get; set; }

        public virtual Trav_Invoice Trav_Invoice { get; set; }
    }
}

