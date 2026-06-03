using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.CreditNotes
{
    public class CreditNoteReturnItemsVM
    {
        public int? Id { get; set; }
        public int? InvoiceId { get; set; }
        public int? InvoiceItemId { get; set; }
        public decimal? Amount { get; set; }
        public string Comments { get; set; }
        public decimal? AmountInvoice { get; set; }
        public decimal? AmountMoneyUSD { get; set; }
        public decimal? AmountMoneyMNX { get; set; } 
        public string Folio { get; set; }
        public string Article { get; set; }
        public string UM { get; set; }
        public decimal? UnitPrice { get; set; }
        public string Currency { get; set; }
        public decimal? AmountReturn { get; set; }
        public decimal IVA { get; set; } 
        public string SatUniKey { get; set; }
        public string ProducServicioSAT { get; set; }
        public string Observation { get; set; }
        public bool CustomerForeig { get; set; }
        public decimal AverageCost { get; set; }

        public int ArticleId { get;set; }
        public decimal? PossibleToReturn { get; set; }
        public bool? ZeroRate { get; set; }
        public string Series { get; set; }
        public bool? InvoiceFromManifiesto { get; set; }
        public decimal? AverageKgPerBox { get; set; }
        public decimal? TotalKG { get; set; }
        public bool? UM_ParentEqualChild { get; set; }
        public decimal? QuantityConversion { get; set; }
        public bool AnyConversion { get; set; } = false;
        public decimal? TotalLot { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal? Cases { get; set; }
        public CreditNoteReturnItemsVM(CFDI_InvoiceItem items)
        {
            this.InvoiceItemId = items.Id;
            this.InvoiceId = items.InvoiceId_FK;
            this.Id = items.Id;
            this.Folio = string.Format("{0}{1}", items.Invoice.Company.CompanyStartFolio.PrefixInvoice, items.Invoice.Folio);
            this.Currency = items.Invoice.Currency.Code;
            this.AverageCost = items.Article.AverageCost;
            this.AmountInvoice = items.Quantity;
            this.ArticleId = items.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", items.Article.Code, items.Article.Name);
             if (items.SaleItem!=null && items.SaleItem.Cat_UnitOfMeasureId_FK!=  items.Article.Cat_UnitOfMeasureId_FK && items.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight > 0 && items.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight != null)
            {
                this.UM = items.SaleItem.UnitOfMeasure.Code;
                this.AnyConversion = true;

                
            }
            else
            {
                this.UM = items.Article.UnitOfMeasure.Code;
            }
            this.UnitPrice = items.UnitPrice;
            this.CustomerForeig = items.Invoice.Customer.Foreign;

            if (!items.Invoice.Customer.Foreign )
            {
                

                if (items.Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1) || items.ZeroRate)
                    this.CustomerForeig = true;

            }
            this.AmountReturn = items.Quantity;
            this.PossibleToReturn = items.Quantity - (items.QuantityReturn == null ? 0 : items.QuantityReturn);
            this.Observation = items.Observations;
            this.Amount = items.Quantity;
            this.AmountReturn = items.QuantityReturn;
            this.ZeroRate = items.ZeroRate;

            var articuloId = items.Cat_ArticleId_FK;

            
            var invoiceOR = items.Invoice.InvoiceRelationNC
                .Select(x => x.Invoice_OR)   
                .FirstOrDefault();

            if (invoiceOR != null)
            {
                
                var invoiceItem = invoiceOR.CFDI_InvoiceItem
                    .FirstOrDefault(i => i.Cat_ArticleId_FK == articuloId);

              
                var unidadMedida = invoiceItem?.SaleItem?.UnitOfMeasure;
                this.UM = unidadMedida.Code;
            }
            this.Comments = items.Observations;
            if (items.CFDI_CreditNoteExtraInfo!=null)
            {
                //this.Comments=string.Format("{0} {1}", items.Quantity/ (items.CFDI_CreditNoteExtraInfo.Warehouse_LotItem.BoxAverangeWeight??0),Resource.Cases); -- RENE ELLOS PONDRAN COMENTARIOS
                this.Cases = items.Quantity / (items.CFDI_CreditNoteExtraInfo.Warehouse_LotItem.BoxAverangeWeight ?? 0);
            }


        }

        public CreditNoteReturnItemsVM(CFDI_InvoiceItem items, decimal IVA, Currency USD, Currency MNX)
        {
            this.InvoiceItemId = items.Id;
            this.InvoiceId = items.InvoiceId_FK;
            this.Id = items.Id;
            this.Folio = string.Format("{0}{1}", items.Invoice.Company.CompanyStartFolio.PrefixInvoice, items.Invoice.Folio);
            this.Currency = items.Invoice.Currency.Code;
            this.AverageCost = items.Article.AverageCost;
            this.AmountInvoice = items.Quantity;
            this.ArticleId = items.Cat_ArticleId_FK;
            this.Article = string.Format("{0} | {1}", items.Article.Code, items.Article.Name);

            if (items.SaleItem != null && items.SaleItem.Cat_UnitOfMeasureId_FK != items.Article.Cat_UnitOfMeasureId_FK && items.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight > 0 && items.PickingListItem.PickingListItemLot.FirstOrDefault().Warehouse_LotItem.BoxAverangeWeight != null)
            {
                this.UM = items.SaleItem.UnitOfMeasure.Code;
                this.AnyConversion = true;

                var BoxAverangeWeight = items.PickingListItem.PickingListItemLot
                    .Select(x => x.Warehouse_LotItem.BoxAverangeWeight)
                    .FirstOrDefault();

                this.QuantityConversion = BoxAverangeWeight;
                this.TotalLot=( items.PickingListItem.PickingListItemLot
                    .Select(x => x.Quantity)
                    .FirstOrDefault())/items.PickingListItem.Quantity;

            }



            else
            {
                this.UM = items.Article.UnitOfMeasure.Code;
            }
            
            this.UnitPrice = items.UnitPrice;
            this.CustomerForeig = items.Invoice.Customer.Foreign;
            if (!items.Invoice.Customer.Foreign)
            {
                this.CustomerForeig = items.Invoice.Customer.Foreign;

                if (items.Invoice.Customer.CustomerShipTo.Any(a => a.TypeOperationId == 1) || items.ZeroRate)
                    this.CustomerForeig = true;

            }

            decimal USD_EX = USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == items.Invoice.Created_Date.Date)?USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == items.Invoice.Created_Date.Date).ExchangeRate:1;
            if (items.Invoice.Cat_CurrencyId_FK == 2)
            {
                this.AmountMoneyUSD = (this.AmountInvoice * this.UnitPrice);
                this.AmountMoneyMNX = ((this.AmountInvoice * this.UnitPrice) * items.Invoice.ExchangeRate);
            }
            else
            {
                this.AmountMoneyMNX = (this.AmountInvoice * this.UnitPrice);
                this.AmountMoneyUSD = ((this.AmountInvoice * this.UnitPrice) / USD_EX);
            } 
            this.AmountReturn = items.Quantity;
            this.PossibleToReturn = items.Quantity - (items.QuantityReturn == null ? 0 : items.QuantityReturn);
            this.AmountReturn = items.QuantityReturn;
            this.ZeroRate = items.ZeroRate;
        }
        public CreditNoteReturnItemsVM(PickingListItemLot  itemLot, CFDI_InvoiceItem items) 
        {
            this.InvoiceItemId = items.Id;
            this.InvoiceId = items.InvoiceId_FK;
            this.Id = items.Id;
            this.Folio = string.Format("{0}{1}", items.Invoice.Company.CompanyStartFolio.PrefixInvoice, items.Invoice.Folio);
            this.Currency = items.Invoice.Currency.Code;
            this.AverageCost = items.Article.AverageCost;

                 
                this.ArticleId = items.Cat_ArticleId_FK;
                this.Article = string.Format("{0} | {1}", items.Article.Code, items.Article.Name);

            
            this.AmountInvoice = itemLot.Quantity;
                       this.UM = items.Article.UnitOfMeasure.Code;
            this.UnitPrice = items.UnitPrice;
            this.CustomerForeig = items.Invoice.Customer.Foreign;

            this.AmountReturn = itemLot.Warehouse_LotItem.CurrentQuantity;
            this.PossibleToReturn = itemLot.Quantity- this.AmountReturn;

            this.ZeroRate = items.ZeroRate;

            try
            { 
                this.Series = itemLot.Warehouse_LotItem.NoSerie;
            }
            catch 
            {

            }

        }

        public CreditNoteReturnItemsVM(PickingListItemManifiesto itemManifiesto, CFDI_InvoiceItem items)
        {
            this.InvoiceItemId = items.Id;
            this.InvoiceId = items.InvoiceId_FK;
            
            this.Id = itemManifiesto.Id;
            this.Folio = string.Format("{0}{1}", items.Invoice.Company.CompanyStartFolio.PrefixInvoice, items.Invoice.Folio);
            this.Currency = items.Invoice.Currency.Code;
            this.AverageCost = items.Article.AverageCost;
            this.IVA = items.Invoice.IVA;
           
                this.ArticleId = itemManifiesto.CatArticle_ItemId_FK;
                this.Article = string.Format("{0} | {1}", itemManifiesto.Article.Code, itemManifiesto.Article.Name);

            
            this.AmountInvoice =itemManifiesto.NumberBox;
            this.UM = items.Article.UnitOfMeasure.Code;
            this.UnitPrice = items.UnitPrice;
            this.CustomerForeig = items.Invoice.Customer.Foreign;

            
            this.PossibleToReturn =itemManifiesto.NumberBox-(itemManifiesto.AmountBoxesReturned??0);
            this.AmountReturn = itemManifiesto.AmountBoxesReturned??0;
            this.AverageKgPerBox = itemManifiesto.BoxAverangeWeight;

            this.ZeroRate = items.ZeroRate;
            this.InvoiceFromManifiesto = true;

            this.UM_ParentEqualChild = itemManifiesto.Article.Cat_UnitOfMeasureId_FK == itemManifiesto.PickingListItem.SaleItem.Article.Cat_UnitOfMeasureId_FK;
            
        }
        public CreditNoteReturnItemsVM() { }

    }
}