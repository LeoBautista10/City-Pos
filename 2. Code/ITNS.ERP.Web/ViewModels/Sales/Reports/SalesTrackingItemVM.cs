using iTextSharp.text.pdf.qrcode;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using Microsoft.Ajax.Utilities;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Reports
{
    public class SalesTrackingItemVM
    {
        public int Id { get; set; }
        public string Folio { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Taxes { get; set; }
        public decimal Rentention { get; set; }
        public decimal RetentionMXN { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotalMXN { get; set; }
        public decimal TaxesMXN { get; set; }
        public decimal TotalMXN { get; set; }
        public string UM { get; set; }
        public List<string> Articles { get; set; }
        public string Customer { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int TypeOperation { get; set; }
        public string Operation { get; set; }
        public int Cat_TypeInvoiceId { get; set; }
        public DateTime CreatedDate { get; set; }
        ///1=venta
        ///2=Picking
        ///3=FActura
        ///4=Compra
        ///5//recepcion
        public enum Operacion
        {
            Sale = 1,
            PickingList = 2,
            invoice = 3,
            Purchase = 4,
            Reception = 5

        }
        
        public SalesTrackingItemVM(Model.Sale s) 
        {
            
            this.TypeOperation = 1;
            this.Operation = Resource.Sale;
            this.Id = s.Id;
            this.Folio = string.Format("{0}{1}",s.Company.CompanyStartFolio.PrefixSale,s.Folio);
            this.Currency = s.Currency.Code;
            this.ExchangeRate = s.ExchangeRate;
            this.Customer = string.Format("{0} | {1}",s.Customer.Code,s.Customer.Name);
            this.RequiredDate = s.CommitmentDate;
            this.CreatedDate = s.Created_Date;

            List<string> Article = new List<string>();
            if (s.SaleItem != null)
            {
                foreach (SaleItem item in s.SaleItem)
                {
                    SubTotal += item.UnitPrice * item.Quantity;
                    Article.Add(string.Format("{0} | {1} | {2}", item.Article.Code, item.Article.Name, item.Article.UnitOfMeasure.Code));
                }
            }
            
            this.Articles = Article;

            if (s.IVA > 0 && s.Customer.Foreign && s.CustomerShipTo.TypeOperationId!=1)
                this.Taxes = (SubTotal * s.IVA)/100;

            this.Total = this.SubTotal + this.Taxes;
            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.TotalMXN = this.Total * this.ExchangeRate;
           
        }

        public SalesTrackingItemVM(Model.PickingList s, bool Invoice)
        {
            if (!Invoice)
            {
                this.TypeOperation = 2;
                this.Operation = Resource.PickingList;
                this.Id = s.Id;
                this.Folio = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixPickingList, s.Folio);
                this.Currency = s.Sale.Currency.Code;
                this.ExchangeRate = s.Sale.ExchangeRate;
                this.Customer = string.Format("{0} | {1}", s.Sale.Customer.Code, s.Sale.Customer.Name);
                this.DeliveryDate = s.PickingListItem.FirstOrDefault().DateOfDelivery.Value;
                this.RequiredDate = s.PickingListItem.FirstOrDefault().SaleItem.RequiredDate;
                this.CreatedDate = s.Created_Date;

                List<string> Article = new List<string>();
                if (s.PickingListItem != null)
                {
                    foreach (PickingListItem item in s.PickingListItem)
                    {
                        SubTotal += item.SaleItem.UnitPrice * item.Quantity;
                        Article.Add(string.Format("{0} | {1} | {2}", item.SaleItem.Article.Code, item.SaleItem.Article.Name, item.SaleItem.Article.UnitOfMeasure.Code));
                    }
                }

                this.Articles = Article;

                if (s.Sale.IVA > 0 && s.Sale.Customer.Foreign && s.Sale.CustomerShipTo.TypeOperationId != 1)
                    this.Taxes = (SubTotal * s.Sale.IVA) / 100;

               
            }
            else 
            {
                this.TypeOperation = 3;
                this.Operation = Resource.Invoice;
                this.Id = s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().InvoiceId_FK;
                this.Folio = string.Format("{0}{1}", s.Sale.Company.CompanyStartFolio.PrefixInvoice, s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().Invoice.Folio);
                this.Currency = s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().Invoice.Currency.Code;
                this.ExchangeRate = s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().Invoice.ExchangeRate;
                this.Customer = string.Format("{0} | {1}", s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.Code, s.PickingListItem.FirstOrDefault().CFDI_InvoiceItem.FirstOrDefault().Invoice.Customer.Name);
                this.CreatedDate = s.Created_Date;

                foreach (PickingListItem item in s.PickingListItem)
                {
                    foreach(CFDI_InvoiceItem invoice in item.CFDI_InvoiceItem)
                    {
                        SubTotal += invoice.Amount;
                        this.Taxes += invoice.IVA;
                    }
                }
            }

            this.Total = this.SubTotal + this.Taxes;
            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.TotalMXN = this.Total * this.ExchangeRate;

        }



        public SalesTrackingItemVM(Model.PurchaseOrderItem PItem)
        {
            this.TypeOperation = 4;
            this.Operation = Resource.Purchase;
            this.Id = PItem.PO_PurchaseOrderId_FK;
            this.Folio = string.Format("{0}{1}", PItem.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder, PItem.PurchaseOrder.Folio);
            this.Currency = PItem.PurchaseOrder.Quotation.Currency.Code;
            this.ExchangeRate = PItem.PurchaseOrder.ExchangeRate;
            this.Customer = string.Format("{0} | {1}", PItem.PurchaseOrder.Provider.Code, PItem.PurchaseOrder.Provider.Name);
            this.RequiredDate = PItem.PurchaseOrder.RequiredDate;
            this.CreatedDate = PItem.Created_Date;

            List<string> Article = new List<string>
            {
                string.Format("{0} | {1} | {2}", PItem.Article.Code, PItem.Article.Name, PItem.Article.UnitOfMeasure.Code)
            };
      

            this.SubTotal = PItem.SubTotal;
            this.Articles = Article;

            if (PItem.PurchaseOrder.IVA > 0)
                this.Taxes = (SubTotal * PItem.PurchaseOrder.IVA) / 100;
            this.Rentention = PItem.RetentionAmount==null?0:PItem.RetentionAmount.Value;

            this.RetentionMXN = this.Rentention * this.ExchangeRate;
                
            this.Total = this.SubTotal + this.Taxes;

            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.TotalMXN = this.Total * this.ExchangeRate;
        }

        
        //Factura Servicio
        public SalesTrackingItemVM(Model.CFDI_Invoice Invoice)
        {
            this.TypeOperation = 3;
            this.Operation = Resource.Invoice;
            this.Id = Invoice.Id;
            this.Folio = string.Format("{0}{1}", Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice.Folio);
            this.Currency = Invoice.Currency.Code;
            this.ExchangeRate = Invoice.ExchangeRate;
            this.Customer = string.Format("{0} | {1}", Invoice.Customer.Code, Invoice.Customer.Name);
            this.CreatedDate = Invoice.Created_Date;

            this.Cat_TypeInvoiceId = Invoice.Cat_TypeInvoiceId_FK.Value;
            List<string> Article = new List<string>
            {
               "" //string.Format("{0} | {1} | {2}", Invoice. Article.Code, Invoice.Article.Name, Invoice.Article.UnitOfMeasure.Code)
            };


            this.SubTotal = Invoice.SubTotal;
            this.Articles = Article;

            if (Invoice.IVA > 0 && (Invoice.SubTotal<Invoice.Total))
                this.Taxes = (SubTotal * Invoice.IVA) / 100;

            this.Rentention = Invoice.RetentionAmount == null ? 0 : Invoice.RetentionAmount.Value;

            

            this.Total = (this.SubTotal + this.Taxes)-this.Rentention;

            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.RetentionMXN = this.Rentention * this.ExchangeRate;
            this.TotalMXN = this.Total * this.ExchangeRate;
        }

        //Recepcion
        public SalesTrackingItemVM( Model.ReceptionItem receptionItem)
        {
            this.TypeOperation = 5;
            this.Operation = Resource.Reception;
            this.Id = receptionItem.RE_ReceptionId_FK;
            this.Folio = string.Format("{0}{1}",receptionItem.Reception.Company.CompanyStartFolio.PrefixReception, receptionItem.Reception.Folio);
            this.Currency = receptionItem.Reception.PurchaseOrder.Quotation.Currency.Code;
            this.ExchangeRate = receptionItem.Reception.ExchangeRate;
            this.Customer = string.Format("{0} | {1}", receptionItem.Reception.PurchaseOrder.Provider.Code,receptionItem.Reception.PurchaseOrder.Provider.Name);
            this.RequiredDate = receptionItem.PurchaseOrderItem.PurchaseOrder.RequiredDate;
            this.DeliveryDate = receptionItem.Created_Date;
            this.CreatedDate = receptionItem.Created_Date;

            List<string> Article = new List<string>();
            

            //foreach(var item in receptionItem.ReceptionItem)
            //{
                this.SubTotal = receptionItem.PurchaseOrderItem.UnitCost * receptionItem.ToReceive;
                Article.Add(string.Format("{0} | {1} | {2}", receptionItem.PurchaseOrderItem.Article.Code, receptionItem.PurchaseOrderItem.Article.Name, receptionItem.PurchaseOrderItem.Article.UnitOfMeasure.Code));
            //}

            
            this.Articles = Article;

            if (receptionItem.Reception.PurchaseOrder.IVA > 0)
                this.Taxes = (SubTotal * receptionItem.Reception.PurchaseOrder.IVA) / 100;
            else
                this.Taxes = 0;

            if (receptionItem.Reception.PurchaseOrder.Retention && receptionItem.Reception.PurchaseOrder.RetentionRate != null)
                this.Rentention = (this.SubTotal * receptionItem.Reception.PurchaseOrder.RetentionRate.Value) / 100;
            else
                this.Rentention = 0;
            

            this.RetentionMXN = this.Rentention * this.ExchangeRate;

            this.Total = (this.SubTotal + this.Taxes)-this.Rentention;

            this.SubTotalMXN = this.SubTotal * this.ExchangeRate;
            this.TaxesMXN = this.Taxes * this.ExchangeRate;
            this.RetentionMXN = this.Rentention * this.ExchangeRate;

            this.TotalMXN = this.Total * this.ExchangeRate;

        }

        public SalesTrackingItemVM() { }

    }
}