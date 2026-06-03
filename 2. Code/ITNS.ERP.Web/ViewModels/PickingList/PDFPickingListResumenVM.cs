using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PDFPickingListResumenVM
    {
        public int Account { get; set; }
        public int SaleOrder { get; set; }
        public CompanyVM _Company { get; set; }
        public int ProviderNumber { get; set; }
        public string TaxRegime { get; set; }
        public string Description { get; set; }    
        public decimal Amount { get; set; }
        public decimal AdvancePayment { get; set; }
        public decimal AdvancePercentage { get; set; }
        public DateTime PrintDate { get; set; }
        public decimal BalanceAvailable { get; set; }
        public int Cicle { get; set; }
        public string PaymentType { get; set; }
        public int InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalEstimated { get; set; }
        public int PercentageTEvsContract { get; set; }
        public decimal AdvanceAmortization { get; set; }
        public decimal FivePercentWarrantyFond { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IVA { get; set; }
        public decimal TotalPay { get; set; }
        public decimal Accumulated { get; set; } //duda debido al %total estimado vs contrato, checar

        public PDFPickingListResumenVM(Model.Sale p)
        {
            this._Company = new CompanyVM(p.Company);
            this.TaxRegime = "2";
            //this.ProviderNumber =
            //this. Account =
            //this.SaleOrder =
            //this.Description =
            //this.Amount = 
            //this.AdvancePayment =
            //this.AdvancePercentage =
            //this.PrintDate =
            //this.BalanceAvailable =
            //this.Cicle =
            //this.PaymentType =
            //this.InvoiceNumber =
            //this.InvoiceDate =
            //this.TotalEstimated =
            //this.PercentageTEvsContract =
            //this.AdvanceAmortization =
            //this.FivePercentWarrantyFond =
            //this.SubTotal =
            //this.IVA =
            //this.TotalPay =
            //this.Accumulated =
        }

        public PDFPickingListResumenVM() { }
    }

    
}