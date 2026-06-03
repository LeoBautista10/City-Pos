using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Trav_Invoice : CommonTableTrackingWithId
    {
        public Trav_Invoice()
        {
            this.Trav_re_Invoice_Item = new HashSet<Trav_re_Invoice_Item>();
            this.Trav_Invoice_File = new HashSet<Trav_Invoice_File>();
            this.Trav_Invoice_Tax = new HashSet<Trav_Invoice_Tax>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public int Trav_TypeExpenseId_FK { get; set; }

        public string Folio { get; set; }
        public string UUID { get; set; }
        public string ProviderRFC { get; set; }
        public string ProviderName { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public decimal ExchangeRate { get; set; }
        public DateTime InvoiceDate { get; set; } 
        public int? Days { get; set; }

        public ITNS.ERP.Model.System.enums.TravelExP.TravItemReject TravItemReject { get; set; } 
        public ITNS.ERP.Model.System.enums.TravelExP.TypeRegion TypeRegion { get; set; }
        public virtual Company Company { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Trav_TypeExpense Trav_TypeExpense { get; set; } 

        public virtual ICollection<Trav_re_Invoice_Item> Trav_re_Invoice_Item { get; set; }

        public virtual ICollection<Trav_Invoice_File> Trav_Invoice_File { get; set; }

        public virtual ICollection<Trav_Invoice_Tax> Trav_Invoice_Tax { get; set; }

    }
}
