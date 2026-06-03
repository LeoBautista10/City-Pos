using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Reports
{
    public class POunitCostVM
    {
        public POunitCostVM() { }
        public int Id { get; set; }
        public string Folio { get; set; } 
        public int LogisticTypeId { get; set; }
        public string LogisticType { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal QuantityOR { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; } 

        public decimal POExchangeRate { get; set; }
        public DateTime PoCreateDate { get; set; }
        public decimal PoExpense { get; set; }

        public decimal INVEchangeRate { get; set; }
        public DateTime INVCreateDate { get; set; }
        public decimal INVExpense { get; set; }

        public decimal PAYEchangeRate { get; set; }
        public DateTime PAYCreateDate { get; set; }
        public decimal PAYExpense { get; set; }

        public POunitCostVM(PurchaseOrder item)
        {
            this.Id = item.Id;
            this.Folio = item.Company.CompanyStartFolio.PrefixPurchaseOrder + item.Folio; 
            this.UnitOfMeasureId = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK;
            this.UnitOfMeasure = item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.QuantityOR = item.PurchaseOrderItem.Sum(s => s.Quantity);
            this.Quantity = item.PurchaseOrderItem.Sum(s=> s.Quantity / s.UnitOfMeasureConversion.Equivalent);
            this.Total = item.PurchaseOrderItem.Sum(s => s.Quantity * s.UnitCost);
            this.POExchangeRate = item.ExchangeRate;
            this.PoCreateDate = item.Created_Date;
            this.PoExpense = (this.Total * this.POExchangeRate)/this.Quantity;

            if (item.PPInvoiceOC.Any(a => !a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9
                && !a.PPInvoice.CreditNote && !a.PPInvoice.Advance && !a.PPInvoice.Third_Parties))
            {
                PPInvoice Product = item.PPInvoiceOC.Where(a => !a.PPInvoice.Complement && a.PPInvoice.PP_InvoiceStatusID_FK != 9
                && !a.PPInvoice.CreditNote && !a.PPInvoice.Advance && !a.PPInvoice.Third_Parties).FirstOrDefault().PPInvoice;

                this.INVEchangeRate = Product.WinLostHistoryItem.Any()? Product.WinLostHistoryItem.FirstOrDefault().ExchangeRate_OR: Product.Rate;
                this.INVCreateDate = Product.InvoiceDate.Value;
                this.INVExpense = (this.Total * this.INVEchangeRate) / this.Quantity; 

                if (Product.PPTransactionInvoice.Count() != 0)
                {
                    BankTransaction BK = Product.PPTransactionInvoice.FirstOrDefault().BankTransaction;
                    this.PAYEchangeRate = BK.ExchangeRate.Value;
                    this.PAYCreateDate = BK.Date_Bank.Value;
                    this.PAYExpense = (this.Total * this.PAYEchangeRate) / this.Quantity; 
                }
            }

            if (item.Logistic.Count != 0)
            {
                Model.Logistic log = item.Logistic.FirstOrDefault();
                this.LogisticType = log.TypeLogistic.Name;
                this.LogisticTypeId = log.Cat_TypeLogisticId_FK;
            }
             
    }
    }
}