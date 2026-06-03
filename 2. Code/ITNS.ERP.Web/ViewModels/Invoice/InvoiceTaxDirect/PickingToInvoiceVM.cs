using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect
{
    public class PickingToInvoiceVM
    {
        public int? PickingId { get; set; }
        public string Folio { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TotalTaxes { get; set; }
        public decimal? Total { get; set; }
        public List<InvoiceItemVM> Items { get; set; } 

        public PickingToInvoiceVM(Model.PickingList p, string PickingPrefix, decimal Tax) {
            this.PickingId = p.Id;
            this.Folio =string.Format("{0}{1}", PickingPrefix, p.Folio);
            p.PickingListItem.ToList()
                             .ForEach(item => this.Items.Add(new InvoiceItemVM(item, Tax)));

            this.SubTotal = this.Items.Sum(a => a.SubTotal);
            this.TotalTaxes = this.Items.Sum(a => a.Impuesto);
            this.Total = this.Items.Sum(a => a.Importe);

        }
        public PickingToInvoiceVM() { }
    }

  
}