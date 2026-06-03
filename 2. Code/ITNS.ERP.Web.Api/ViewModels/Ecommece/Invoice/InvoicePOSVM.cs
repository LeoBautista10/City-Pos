using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class InvoicePOSVM
    {
        public int? OperationToInvoiceId { get; set; }
        public int? WarehouseId { get; set; }
        public string Folio { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TotalTaxes { get; set; }
        public decimal? Total { get; set; }
        public bool ToInvoice { get; set; }
        public List<InvoiceItemVM> Items { get; set; } = new List<InvoiceItemVM>();

        public InvoicePOSVM(Model.SA_POS pos, decimal? TaxValue)
        {
            this.OperationToInvoiceId = pos.Id;
            this.WarehouseId = pos.Cat_BranchOfficeId_FK;
            this.Folio = pos.Folio;


            this.Items = pos.SA_POSItems?.Select(a => new InvoiceItemVM(a, TaxValue)).ToList();


            this.SubTotal = this.Items.Sum(a => a.SubTotal);
            this.TotalTaxes = this.Items.Sum(a => a.Impuesto);
            this.Total = this.Items.Sum(a => a.Importe);
        }

        public InvoicePOSVM(Model.PickingList p, string PickingPrefix, decimal Tax)
        {
            this.OperationToInvoiceId = p.Id;
            this.Folio = string.Format("{0}{1}", PickingPrefix, p.Folio);
            this.Items = p.PickingListItem?.Select(item => new InvoiceItemVM(item, Tax)).ToList();

            this.SubTotal = this.Items.Sum(a => a.SubTotal);
            this.TotalTaxes = this.Items.Sum(a => a.Impuesto);
            this.Total = this.Items.Sum(a => a.Importe);

        }
        public InvoicePOSVM() { }
    }
}