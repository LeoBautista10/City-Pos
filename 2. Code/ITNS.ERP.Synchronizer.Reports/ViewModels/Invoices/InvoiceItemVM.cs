using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices
{
    public class InvoiceItemVM
    {
        public int? Id { get; set; }
        public int? SA_SaleItemId_FK { get; set; }
        public string Article { get; set; }
        public string ArticleName { get; set; }
        public int? ArticleId { get; set; }
        public string Code_SAT { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? AverageCost { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal? QuantityToBeSupplied { get; set; }
        public decimal? AmountInvoiced { get; set; }
        public decimal? Remaining { get; set; }
        public decimal? Invoice { get; set; }
        public bool? Invoiced { get; set; }
        public string FolioNomenclature { get; set; }
        public int? PickingListId { get; set; }
        public decimal? Impuesto { get; set; }
        public decimal? Importe { get; set; }
        public decimal? IVA { get; set; }
        public string Observation { get; set; }
        public string UMSAT { get; set; }
        public string ImportRequest { get; set; }
        public decimal? RetentionAmount { get; set; }
        public string ObservationInSale { get; set; }
        public string Seller { get; set; }
        public List<InvoiceItem_ItemVM> Lst_item_items { get; set; }
        //public List<InvoiceItemTaxVM> Lst_InvoiceItemTaxVM { get; set; }

        public bool Discount { get; set; }
        public decimal? DiscountValue { get; set; }

  
        public InvoiceItemVM(CFDI_InvoiceItem i)
        {
            this.Id = i.Id;
            this.Observation = i.Observations;
            if (i.PickingListItem != null)
            {
                this.Article = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);//i.Article.Code; //string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            }
            else
            {
                this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
            }
            this.ArticleName = i.Article.Name;
            this.UnitOfMeasure = i.Article.UnitOfMeasure.Code;
            this.UMSAT = string.Format("{0} | {1}", i.Article.UnitOfMeasure.CodeSat, i.Article.UnitOfMeasure.DescriptionSAT);
            this.UnitPrice = i.UnitPrice;
            this.Importe = i.Amount;
            this.Observation = i.Observations;
            this.QuantityToBeSupplied = i.Invoice.Cat_SAT_TypeDocumentId_FK != 3 ? (i.Amount / (this.UnitPrice == 0 ? 1 : this.UnitPrice)) : 0;

            if (i.PickingListItem != null)
            {
                this.FolioNomenclature = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixPickingList, i.PickingListItem.PickingList.Folio);
            }
            this.Lst_item_items = new List<InvoiceItem_ItemVM>
            {
                new InvoiceItem_ItemVM(i, i.Invoice.IVA)
            };
            this.ImportRequest = i.ImportRequest;
            this.RetentionAmount = i.RetentionAmount;
            //this.Lst_InvoiceItemTaxVM = new List<InvoiceItemTaxVM>();
            //foreach (var tax in i.CFDI_InvoiceItemTaxes)
            //{
            //    Lst_InvoiceItemTaxVM.Add(new InvoiceItemTaxVM(tax));
            //}
        }

      
        public InvoiceItemVM() { }
    }
}
