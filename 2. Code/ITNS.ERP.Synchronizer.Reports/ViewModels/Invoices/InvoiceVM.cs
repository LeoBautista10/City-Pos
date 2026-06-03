
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Invoices
{
   public class InvoiceVM
    {
        public int? Id { get; set; }
        public string FolioNomenclature { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public string Currency { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? Total { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Paid { get; set; }
        public decimal? ToPay { get; set; }
        public string Observations { get; set; }
        public bool? StatusReturn { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public string User { get; set; }
        public List<string> Seller { get; set; }
        public DateTime Date { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
       
        public string ShipTos { get; set; }
        public List<InvoiceItemVM> Lst_items { get; set; }
       
        public int InvoiceStatusId_FK { get; set; }
        public string PurchaseOrder { get; set; }
        public string Created_Date { get; set; }

        public decimal AmounMNX { get; set; }
        public decimal AmountUSD { get; set; }

        public DateTime DateInvoice { get; set; }

        

        public string UUID { get; set; }


        public int StatusID { get; set; }
        public string Status { get; set; }
        public bool InvoiceWithNCorCP { get; set; }
        public string TypeInvoiceName { get; set; }

        public bool Retention { get; set; }
        public decimal? RetentionRate { get; set; }
        public decimal? RetentionAmount { get; set; }
        public int? TaxeId { get; set; }
        public decimal? TaxValueRetention { get; set; }


        public bool WithIVA { get; set; }
        public bool OrderReference { get; set; }
        public int? ReferenceId { get; set; }
        public bool? ZeroRate { get; set; }
      

        public List<string> InvoiceFolio { get; set; }
        public bool Discount { get; set; }
        public decimal? DiscountRate { get; set; }
        
        public bool FromPortalC { get; set; }
        public bool HaveAnyCN { get; set; }
        public InvoiceVM(Model.CFDI_Invoice I)
        {
            this.Id = I.Id;
            this.FromPortalC = I.FromPortalC == null ? false : I.FromPortalC.Value;
            this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixInvoice, I.Folio);
            if (I.Cat_TypeInvoiceId_FK == 2 || I.Cat_TypeInvoiceId_FK == 3)
            {
                this.FolioNomenclature = string.Format("{0}{1}", I.Company.CompanyStartFolio.PrefixCreditNote, I.Folio);
            }
            this.User = I.User.FullName;


            ///NOTA!!
            ///+la factura no se liga con la venta, la factura se liga con el pcking y el picking ala venta
            ///



            this.Date = I.Created_Date;
            this.Created_Date = I.Created_Date.ToString();
            this.UUID = I.UUID;
            this.CustomerId = I.Cat_CustomerId_FK;
            this.Cat_CurrencyId = I.Cat_CurrencyId_FK;
            this.Currency = I.Currency != null ? I.Currency.Code : "";
            this.ExchangeRate = I.ExchangeRate;
            this.Cat_SAT_WayToPayId = I.Cat_SAT_WayToPayId_FK;
            this.Cat_SAT_PaymentMethodId = I.Cat_SAT_PaymentMethodId_FK;
            this.Observations = I.Observations;
            this.Customer = string.Format("{0} | {1}", I.Customer.Code, I.Customer.Name);

            this.StatusID = I.InvoiceStatusId_FK;
            this.Status = I.InvoiceStatus.Name;
            this.PurchaseOrder = I.PurchaseOrder;




            if (I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10) ||
                 I.TransactionInvoice.Any())
                this.InvoiceWithNCorCP = true;

            if (I.CustomerShipTo != null)
                this.ShipTos = I.CustomerShipTo.Name;
            else
            {
                if (I.CFDI_InvoiceItem.Any(a => a.SA_SaleItemId_FK != null))
                {
                    var Ship = I.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.CustomerShipTo.Name).FirstOrDefault();

                    if (Ship != null)
                        this.ShipTos = Ship;
                }

            }

            if (I.InvoiceStatusId_FK == 9 || I.InvoiceStatusId_FK == 10)
            {
                this.Total = 0;
            }
            else
            {
                this.Total = I.Total;
            }

            if (I.Cat_CurrencyId_FK == 2)
            {
                this.AmountUSD = this.Total.Value;
                this.AmounMNX = 0;
            }
            else
            {
                this.AmounMNX = this.Total.Value;
                this.AmountUSD = 0;
            }

            this.InvoiceStatusId_FK = I.InvoiceStatusId_FK;

            if (I.CFDI_InvoiceItem != null)
            {
                List<InvoiceItemVM> lst = new List<InvoiceItemVM>();
                this.Seller = new List<string>();
                foreach (var item in I.CFDI_InvoiceItem)
                {
                    InvoiceItemVM invoiceItem = new InvoiceItemVM(item);
                    lst.Add(invoiceItem);

                    if (invoiceItem.Seller != "" && invoiceItem.Seller != null)
                    {
                        if (!this.Seller.Any(a => a == invoiceItem.Seller))
                            this.Seller.Add(invoiceItem.Seller);
                    }
                }

                this.Lst_items = lst;
            }

            this.Retention = I.Retention;
            this.RetentionAmount = I.RetentionAmount;
            this.RetentionRate = I.RetentionRate;
            this.TaxValueRetention = I.RetentionRate;
            this.HaveAnyCN = I.InvoiceRelationAP.Any(a => a.Invoice_NC.InvoiceStatusId_FK != 9 && a.Invoice_NC.InvoiceStatusId_FK != 10);
            this.Discount = (I.DiscountRate != null && I.DiscountRate > 0);
            this.DiscountRate = I.DiscountAmount;


        }

        public InvoiceVM() { }
    }
}
