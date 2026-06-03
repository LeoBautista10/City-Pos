using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Invoices
{
   public class InvoiceVM
    {

        public string Origin{get;set;} 
                public string  Status{get;set;} 
                public bool AnyCreditNote{get;set;} 
                public string  UUID{get;set;} 
                public string  Folio{get;set;} 
                public string  Seller{get;set;} 
                public string  BilledBy{get;set;}
        public string CustomerCode { get; set; }
        public string  Customer{get;set;} 
                public string  ConsignedTo{get;set;} 
                public DateTime  BillingDate{get;set;} 
                public string  Currency{get;set;} 
                public decimal ExchangeRate{get;set;} 
                public decimal AmountUSD { get; set; }
                public decimal AmountMXN { get;set;}
                public string PickingList{get;set;}
                public int InvoiceStatusId_FK { get; set; }

        public InvoiceVM() { }
        public InvoiceVM(Model.CFDI_Invoice I, string Language)
        {
            this.Origin = I.FromPortalC == true ? "Portal Clientes" : "Azul";
            this.Folio = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Language);
            switch (I.InvoiceStatusId_FK)
            {
                case 1:
                    this.Status = Resource.Pending2;
                    break;
                case 2:
                    this.Status = Resource.Received;
                    break;
                case 3:
                    this.Status = Resource.InvoiceWithCN;
                    break;
                case 4:
                    this.Status = Resource.Programmed;
                    break;
                case 5:
                    this.Status = Resource.Paidout;
                    break;
                case 6:
                    this.Status = Resource.Partial;
                    break;
                case 7:
                    this.Status = Resource.Applied;
                    break;
                case 8:
                    this.Status = Resource.PreCancel;
                    break;
                case 9:
                    this.Status = Resource.Cancelled;
                    break;
                case 10:
                    this.Status = Resource.CanceledWithErrors;
                    break;
                case 15:
                    this.Status = Resource.UnauthorizedCancellation;
                    break;

            }
            this.AnyCreditNote = I.InvoiceStatusId_FK != 3 && I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10);
            this.UUID = I.UUID;
            this.Seller = "";
            this.BilledBy = I.User.FullName;
            this.CustomerCode = I.Customer.Code;
            this.Customer = I.Customer.Name;

            if (I.CustomerShipTo != null)
                this.ConsignedTo = I.CustomerShipTo.Name;
            else
            {
                if (I.CFDI_InvoiceItem.Any(a => a.SA_SaleItemId_FK != null))
                {
                    var Ship = I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo.Name).FirstOrDefault();

                    if (Ship != null)
                        this.ConsignedTo = Ship;
                }

            }

            this.BillingDate = I.Created_Date;
            this.Currency = I.Currency?.Code;
            this.ExchangeRate = I.ExchangeRate;
            decimal Total = (I.InvoiceStatusId_FK == 9 || I.InvoiceStatusId_FK == 10) ? 0 : I.Total;



            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = Total;
                this.AmountMXN = 0;
            }
            else
            {
                this.AmountMXN = Total;
                this.AmountUSD = 0;
            }

            List<string> Picking = new List<string>();

            if (I.CFDI_InvoiceItem.Count > 0)
            {
                if (I.CFDI_InvoiceItem.Any(a => a.PickingListItem != null))
                {
                    var Picikins = I.CFDI_InvoiceItem.Select(a =>string.Format("{0}{1}",I.Company.CompanyStartFolio.PrefixPickingList, a.PickingListItem.PickingList.Folio))
                                                     .Distinct()
                                                     .ToList();

                    if (Picikins.Count > 0)
                        this.PickingList = string.Join(",", Picikins.ToArray());
                }
            }

        }
    }
}
