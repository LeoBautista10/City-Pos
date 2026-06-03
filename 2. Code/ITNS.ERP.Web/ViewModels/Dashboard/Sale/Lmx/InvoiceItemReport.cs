using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Sale.Lmx
{
    public class InvoiceItemReport
    {
        public string Segmento { get; set; }
        public int InvoiceId { get; set; }
        public string Invoice { get; set; }
        public int PurchaseOrderId { get; set; }
        public string PurchaseOrder { get; set; }

        public DateTime? DateSale { get; set; }
        public DateTime DueDateInvoice { get; set; }
        public DateTime? DatePay { get; set; }
        public int StatusId { get; set; }
        public string Lot { get; set; }
        public string ItemCode { get; set; }
        public string Item { get; set; }
        public int ItemId { get; set; }
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string Customer { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Seller { get; set; }
        public decimal Quantity { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Subtotal_MXN { get; set; }
        public decimal SpecificCost { get; set; }

        public decimal OtherExpenses { get; set; }

        public decimal Utility { get; set; }
        public decimal Utility_Percentage { get; set; }
        public decimal Sale_PO_Percentage { get; set; }
        public decimal Cost_Item { get; set; }
        public decimal Cost_Expenses { get; set; }
        public decimal Percentage { get; set; }

        public InvoiceItemReport(Model.CFDI_InvoiceItem i ) {
            this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixInvoice, i.Invoice.Folio);

            if (i.Invoice.SAT_TypeDocument.Code == "E")
                this.Invoice = string.Format("{0}{1}", i.Invoice.Company.CompanyStartFolio.PrefixCreditNote, i.Invoice.Folio);

            this.StatusId = i.Invoice.InvoiceStatusId_FK;
            this.InvoiceId = i.InvoiceId_FK;
            this.DateSale = i.SaleItem?.Sale.Created_Date;

            if (i.Invoice.Company.CompanySystemAlteration.StartDateCanBeModifiedForCreditDays && i.Invoice.Cat_TypeInvoiceId_FK == 1 && i.Invoice.StartDateForCreditDays != null)
                this.DateSale = i.Invoice.StartDateForCreditDays.Value;
            else
                this.DateSale = i.Invoice.Created_Date;

            if (i.Invoice.SAT_TypeDocument.Code == "I")
                this.DueDateInvoice = this.DateSale.Value.AddDays(i.PickingListItem.SaleItem.Sale.PaymentTerms.Days);

            if (i.Invoice.TransactionInvoice.Count != 0)
            {
                this.DatePay = i.Invoice.TransactionInvoice
                                        .OrderByDescending(o => o.BankTransaction.Date_Bank)
                                        .Select(s => s.BankTransaction.Date_Bank).FirstOrDefault();
            }

       
        }
        public InvoiceItemReport() { }
    }
}