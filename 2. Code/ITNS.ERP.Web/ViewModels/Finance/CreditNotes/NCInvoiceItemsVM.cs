using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.CreditNotes
{
    public class NCInvoiceItemsVM
    {
        public int? InvoiceId { get; set; }
        public string FolioInvoice { get; set; }
        public string Description { get; set; }
        public string UM { get; set; }
        public string Currency { get; set; }
        public int ArticleId { get; set; }
        public decimal? AmountTotal { get; set; }
        public decimal? AmountTotalsinIVA { get; set; }
        public decimal? Equivalent { get; set; }
        public decimal? Imp { get; set; }

        public string Observations { get; set; }
        public decimal TotalUSD { get; set; }
        public decimal TotalMNX { get; set; }
        public DateTime InvoiceCreated_Date { get; set; } 

        public decimal NewBalance { get; set; }
        public decimal? IVA { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public NCInvoiceItemsVM(CFDI_InvoiceItem items, Currency USD, Currency MNX)
        {
            this.InvoiceId = items.InvoiceId_FK;
            this.FolioInvoice = string.Format("{0}{1}", items.Invoice.Company.CompanyStartFolio.PrefixCreditNote,  items.Invoice.Folio);
            this.Observations = items.Observations;
            this.Observations = items.Observations;
            this.InvoiceCreated_Date = items.Invoice.Created_Date;
            this.UM = items.Article.UnitOfMeasure.Code;
            this.Currency = items.Invoice.Currency.Code;
            this.Description = string.Format("{0} | {1}", items.Article.Code, items.Article.Name);
            this.ArticleId = items.Article.Id;
            if (items.Invoice.Customer.Foreign || items.Invoice.ZeroRate)
            {
                this.IVA = 0;
                this.AmountTotalsinIVA = items.Amount;
            }
            else
            {
                if (items.Invoice.Customer.CustomerShipTo.Any(s => s.TypeOperationId != 1) && !items.Invoice.ZeroRate)
                {
                    

                    this.IVA = items.Amount * (items.IVA / 100);

                    decimal TotalAPP= items.Invoice.InvoiceRelationNC.Select(a => a.InvoiceId_AP).Count(); 
                    if (TotalAPP > 1)
                    {
                        this.IVA /= TotalAPP;
                    }

                    this.AmountTotalsinIVA = items.Amount;
                }
                else
                { 
                    this.IVA = 0;
                    this.AmountTotalsinIVA = items.Amount;
                }
            }
            this.NewBalance = items.Amount + IVA.Value;
            decimal USD_EX = !USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == items.Invoice.Created_Date.Date)?1: USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == items.Invoice.Created_Date.Date).ExchangeRate;

            if (items.Invoice.Cat_CurrencyId_FK == 2)
            {
                this.TotalUSD = NewBalance;
                this.TotalMNX = (NewBalance * items.Invoice.ExchangeRate);
            }
            else
            {
                this.TotalMNX = NewBalance;
                this.TotalUSD = (NewBalance / USD_EX);
            }
            //this.TotalUSD = (NewBalance * items.Invoice.ExchangeRate) / USD;
            //this.TotalMNX = (NewBalance * items.Invoice.ExchangeRate) / MNX;
            this.Quantity = items.Quantity;
            this.UnitPrice = items.UnitPrice;
        }

        public NCInvoiceItemsVM(CFDI_InvoiceRelation Relation, Currency USD)
        {
            CFDI_InvoiceItem item= Relation.Invoice_NC.CFDI_InvoiceItem.First();
            if (Relation.InvoiceId_AP!=null)
            {
                this.InvoiceId = Relation.InvoiceId_AP;
                this.FolioInvoice = string.Format("{0}{1}", Relation.Invoice_AP.Company.CompanyStartFolio.PrefixInvoice, Relation.Invoice_AP.Folio);
                this.Observations = item.Observations;
                this.UM = item.Article.UnitOfMeasure.Code;
                this.Currency = item.Invoice.Currency.Code;
                this.Description = FolioInvoice;// string.Format("{0} | {1}", item.Article.Code, item.Article.Name);
                this.ArticleId = item.Article.Id;
                if (item.Invoice.Customer.Foreign || item.Invoice.ZeroRate)
                {
                    this.IVA = 0;
                    this.AmountTotalsinIVA = item.Amount;
                }
                else
                {
                    if (item.Invoice.Customer.CustomerShipTo.Any(s => s.TypeOperationId != 1) && !item.Invoice.ZeroRate)
                    {

                        if (item.IVA > 0)
                            this.IVA = decimal.Round((decimal)((item.UnitPrice * (item.Invoice.IVA / 100)) / item.Quantity), 2);

                        decimal TotalAPP = item.Invoice.InvoiceRelationNC.Select(a => a.InvoiceId_AP).Count();


                        this.AmountTotalsinIVA = item.Amount / item.Quantity;
                    }
                    else
                    {
                        this.IVA = 0;
                        this.AmountTotalsinIVA = item.Amount;
                    }
                }
                this.NewBalance = (item.Amount / item.Quantity) + IVA.Value;
                decimal USD_EX = !USD.ExchangeRateHistoric.Any(s => s.Created_Date.Date == item.Invoice.Created_Date.Date) ? 1 : USD.ExchangeRateHistoric.SingleOrDefault(s => s.Created_Date.Date == item.Invoice.Created_Date.Date).ExchangeRate;

                if (item.Invoice.Cat_CurrencyId_FK == 2)
                {
                    this.TotalUSD = NewBalance;
                    this.TotalMNX = (NewBalance * item.Invoice.ExchangeRate);
                }
                else
                {
                    this.TotalMNX = NewBalance;
                    this.TotalUSD = (NewBalance / USD_EX);
                }
                //this.TotalUSD = (NewBalance * items.Invoice.ExchangeRate) / USD;
                //this.TotalMNX = (NewBalance * items.Invoice.ExchangeRate) / MNX;
                this.Quantity = 1;
                this.UnitPrice = item.UnitPrice;
            }
           
        }

        public NCInvoiceItemsVM() { }

    }
}

