using ITNS.ERP.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices
{
  public  class InvoicItemVM
    {
        [JsonIgnore]
        public int? Id { get; set; }
        [JsonIgnore]
        public int? SA_SaleItemId_FK { get; set; }
        public string CodigoArticulo { get; set; }
        [JsonIgnore]
        public string ArticleName { get; set; }
        [JsonIgnore]
        public int? ArticleId { get; set; }
        [JsonIgnore]
        public string Code_SAT { get; set; }
        public decimal? PrecioUnitario { get; set; }
        [JsonIgnore]
        public decimal? AverageCost { get; set; }
        [JsonIgnore]
        public string UnitOfMeasure { get; set; }
        public decimal? Cantidad { get; set; }
        [JsonIgnore]
        public decimal? AmountInvoiced { get; set; }
        [JsonIgnore]
        public decimal? Remaining { get; set; }
        [JsonIgnore]
        public decimal? Invoice { get; set; }
        [JsonIgnore]
        public bool? Invoiced { get; set; }
        [JsonIgnore]
        public string FolioNomenclature { get; set; }
        [JsonIgnore]
        public int? PickingListId { get; set; }
        [JsonIgnore]
        public decimal? Impuesto { get; set; }
        [JsonIgnore]
        public decimal? Importe { get; set; }
        [JsonIgnore]
        public decimal? IVA { get; set; }
        [JsonIgnore]
        public string Observation { get; set; }
        [JsonIgnore]
        public string UMSAT { get; set; }
        [JsonIgnore]
        public string ImportRequest { get; set; }
        [JsonIgnore]
        public decimal? RetentionAmount { get; set; }
        [JsonIgnore]
        public string ObservationInSale { get; set; }
        [JsonIgnore]
        public string Seller { get; set; }

        [JsonIgnore]
        public bool Discount { get; set; }
        [JsonIgnore]
        public decimal? DiscountValue { get; set; }

        public InvoicItemVM(CFDI_InvoiceItem i, string PrefixPIL)
        {
            //this.Id = i.Id;

            //this.Observation = i.Observations;
            if (i.PickingListItem != null)
                //this.Articulo = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            this.CodigoArticulo = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0}", i.Article.Code);
            else
                //this.Articulo = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
                this.CodigoArticulo = string.Format("{0}", i.Article.Code);
            //this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;
            //this.UMSAT = string.Format("{0} | {1}", i.Article.UnitOfMeasure.CodeSat, i.Article.UnitOfMeasure.DescriptionSAT);
            this.PrecioUnitario = i.UnitPrice;
            //this.Importe = i.Amount;
            //this.Impuesto = i.Invoice.Customer.Foreign == true ? 0 : (this.Importe * i.Invoice.IVA) / 100;
            this.Cantidad = i.Quantity;
            //this.ImportRequest = i.ImportRequest;

            //if (i.PickingListItem != null)
            //{
            //    if (i.PickingListItem.SaleItem.Sale.CustomerShipTo.TypeOperationId == 1)
            //    {
            //        this.Impuesto = 0;
            //    }
            //    this.PickingListId = i.PickingListItem.Pil_PickingListId_FK;
            //    this.FolioNomenclature = string.Format("{0}{1}", PrefixPIL, i.PickingListItem.PickingList.Folio);
            //}
            //if (i.Invoice.CustomerShipTo != null)
            //{
            //    if (i.Invoice.CustomerShipTo.TypeOperationId == 1)
            //    {
            //        this.Impuesto = 0;
            //    }
            //}
            //this.RetentionAmount = i.RetentionAmount;
            //this.Seller = i.PickingListItem != null ? i.PickingListItem.SaleItem.Sale.User_Seller != null ? i.PickingListItem.SaleItem.Sale.User_Seller.FullName : "" : "";

            //this.Discount = (i.Discount != null && i.Discount > 0);
            //if (this.Discount)
            //    this.DiscountValue = i.Discount;
        }

        public InvoicItemVM() { }
    }
}
