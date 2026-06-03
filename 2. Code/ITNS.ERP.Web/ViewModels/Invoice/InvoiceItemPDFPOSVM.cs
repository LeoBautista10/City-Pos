using ITNS.ERP.Model;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice
{
    public class InvoiceItemPDFPOSVM
    {
        public int? Id { get; set; }
        public int? SA_SaleItemId_FK { get; set; }
        public string ItemCode { get; set; }
        public string NoIdenticacion { get; set; }

        public string Article { get; set; }
        public string ArticleName { get; set; }
        public int? ArticleId { get; set; }
        public string Code_SAT { get; set; }
        public string Description_SAT { get; set; }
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

        public List<InvoiceItemTaxVM> Lst_InvoiceItemTaxVM { get; set; }

        public bool Discount { get; set; }
        public decimal? DiscountValue { get; set; }

        public string FraccionArancelia { get; set; }
        public string UnidadAduana { get; set; }
        public decimal CantidadAduana { get; set; }
        public decimal ValorUnitarioAduana { get; set; }
        public decimal ValorTotalAduana { get; set; }

        public string Serie { get; set; }
        public int? Quantity { get; set; }
        public string Articledescription { get; set; }


        public List<string> LstSerie { get; set; } = new List<string>();
        public List<POSItemsLotVM> Lst_SA_POSItemsLot { get; set; }
        public string Ticket { get; set; }

        public InvoiceItemPDFPOSVM(CFDI_InvoiceItem i)
        {
            this.ArticleId = i.Cat_ArticleId_FK;
            this.Id = i.Id;
            this.Observation = i.Observations;
            if (i.PickingListItem != null)
            {
                this.Article = i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0} | {1}", i.Article.Code, i.Article.Name);//i.Article.Code; //string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
                this.Articledescription= i.PickingListItem.AlternateInvoiceText ? i.PickingListItem.InvoiceText : string.Format("{0}", i.Article.Description);
            }
            else
            {
                this.Article = string.Format("{0} | {1}", i.Article.Code, i.Article.Name);
                this.Articledescription = string.Format("{0}", i.Article.Description);
            }

            this.ItemCode = i.Article.Code;
            this.NoIdenticacion = string.Format("{0}{1}", i.Article.Code, i.Article.Name);
            this.Code_SAT = i.Article?.SAT_ProdServ_Key;
            this.Description_SAT = i.Article?.SAT_ProdServ_KeyDescription;
            this.Quantity = (int)i.Quantity;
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
           
            this.ImportRequest = i.ImportRequest;
            this.RetentionAmount = i.RetentionAmount;
            this.Lst_InvoiceItemTaxVM = new List<InvoiceItemTaxVM>();
            foreach (var tax in i.CFDI_InvoiceItemTaxes)
            {
                Lst_InvoiceItemTaxVM.Add(new InvoiceItemTaxVM(tax));
            }
            //this.Serie=i.



            if (i.SA_POSItems!=null)
            {

                this.Ticket = i.SA_POSItems.SA_POS.Folio;
                if (i.Article.Serialized)
                {
                    i.SA_POSItems.SA_POSItemsLot.ToList().ForEach(serie => this.LstSerie.Add(serie.Warehouse_LotItem.NoSerie));

                    //i.Invoice.SA_POSInvoice.ToList().ForEach(invoice =>
                    //{
                    //    invoice.SA_POS.SA_POSItems.Where(a => a.Cat_ItemId_FK == i.Cat_ArticleId_FK)
                    //                              .ToList()
                    //                              .ForEach(item => item.SA_POSItemsLot.ToList().ForEach(serie => this.LstSerie.Add(serie.Warehouse_LotItem.NoSerie)));



                    //});
                }
            }
         

            this.Lst_SA_POSItemsLot = new List<POSItemsLotVM>();


   


       

        }

       

        public InvoiceItemPDFPOSVM() { }
    }
}