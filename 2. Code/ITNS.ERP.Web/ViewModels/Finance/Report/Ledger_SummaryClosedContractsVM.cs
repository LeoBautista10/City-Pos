using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class Ledger_SummaryClosedContractsVM
    {
        public int Id { get; set; }

        //PO
        public int PO_Id { get; set; }
        public int PurchaseOrderExternalId_FK { get; set; }
        public string Folio_PO { get; set; }
        public int ArticleId { get; set; }
        public string Article { get; set; }
        public string ArticleDescription { get; set; }
        public int PO_CurrencyId { get; set; }
        public string PO_Currency { get; set; }
        public decimal PO_ExchangeRate { get; set; }
        public decimal PO_ExchangeRateAgreed { get; set; }
        public int PO_UnitMeasurementId { get; set; }
        public string PO_UM { get; set; }
        public decimal PO_Quantity { get; set; }
        public decimal PO_Total { get; set; }
        public decimal PO_SubtotalMXN { get; set; }
        public decimal PO_TaxMXN { get; set; }
        public decimal PO_TotalMXN { get; set; }

        public string Provider { get; set; }
        public DateTime PO_CreatedDate { get; set; }

        //SAles
        public DateTime LastSaleDate { get; set; }
        public DateTime DateLastPaidSale { get; set; }
        public decimal SaleCurrency_USD { get; set; }
        public decimal TotalSales_USD_Weighted { get; set; }
        public decimal SaleCurrency_EUR { get; set; }
        public decimal TotalSales_EUR_Weighted { get; set; }
        public decimal SaleCurrency_MXN { get; set; }
        public decimal TotalSales_MXN { get; set; }//Facturas venta - NC
        public int NumberOfSales { get; set; }
        public int TotalSalesPaidFull { get; set; }
        public int NumberPaidSales { get; set; }
        public decimal AverageCollectionDays { get; set; }

        public decimal CostKG { get; set; }
        public decimal CostTotalKG { get; set; }
        public decimal WeightedSalPriceKGMXN { get; set; }


        public decimal Utility_percentage { get; set; }
        public decimal Utility_Money { get; set; }
        public decimal UtilityKG { get; set; }
        

        public decimal SaleQuantity { get; set; }
        public decimal Invoiced { get; set; }
        public decimal Charged { get; set; }

        public decimal SA_Quantity { get; set; }//kg (venta-nc)
        public decimal Adjustment { get; set; }//KG
        public decimal RemainingInventory { get; set; }

        public decimal Income_SubtotalMXN { get; set; }
        public decimal Income_TaxMXN { get; set; }
        public decimal Income_TotalMXN { get; set; }


        //public decimal SA_Tota
        //Otros gastos
        public decimal OE_SubtotalMXN { get; set; }
        public decimal OE_TaxMXN { get; set; }
        public decimal OE_TotalMXN { get; set; }
        //Seguro maritimo
        public decimal MI_SubtotalMXN { get; set; }
        public decimal MI_TaxMXN { get; set; }
        public decimal MI_TotalMXN { get; set; }
        //Costo de fionanciamientio
        public decimal FinanceIn { get; set; }
        public decimal FinanceOut { get; set; }
        public decimal FC_SubtotalMXN { get; set; }
        public decimal FC_TaxMXN { get; set; }
        public decimal FC_TotalMXN { get; set; }

        public decimal LossGain_Money { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? InvoicePaid { get; set; }

        public decimal TotalCosts_MXN { get; set; }

        ///seguro de credito

        public decimal CreditInsurance_TotalMXN { get; set; }
        public decimal EstimatedProfit { get; set; }
        public string Buyer { get; set; }

        ///Costo de distribucion 
        public decimal ValorKG_Mxn { get; set; }
        public decimal DistributionCost_SubtotalMXN { get; set; }
        public decimal DistributionCost_TaxMXN { get; set; }
        public decimal DistributionCost_TotalMXN { get; set; }

        public Ledger_SummaryClosedContractsVM(Model.SummaryClosedContracts sc)
        {
            this.PurchaseOrderExternalId_FK = sc.PurchaseOrderExternalId_FK;
            this.Folio_PO = sc.PurchaseOrderExternal.Folio.ToString();

            this.ArticleId = sc.ArticleId_FK;
            this.Article = string.Format("{0}", sc.Article.Code);
            this.ArticleDescription = sc.Article.Description;
            this.PO_CurrencyId = sc.PO_CurrencyId_FK;
            this.PO_Currency = sc.Currency.Code;
            this.PO_ExchangeRate = sc.PO_ExchangeRate;
            this.PO_UnitMeasurementId = sc.PO_UnitMeasurementId_FK;
            this.PO_UM = sc.UnitOfMeasureConversion.UM_Convert_UnitOfMeasure.Code;
            this.PO_Quantity = sc.PO_Quantity;
            this.PO_Total = sc.PO_Total;
            this.PO_SubtotalMXN = sc.PO_SubtotalMXN;
            this.PO_TaxMXN = sc.PO_TaxMXN;
            this.PO_TotalMXN = sc.PO_TotalMXN;
            var Data_PO = sc.PurchaseOrderExternal.PurchaseOrders.Where(a => a.Sys_PurchaseStatusId_FK == 24).FirstOrDefault();
            if (Data_PO != null)
            {
                this.Provider = string.Format("{0}|{1}", Data_PO.Provider.Code, Data_PO.Provider.Name);
                this.PO_CreatedDate = Data_PO.Created_Date;
                this.PO_Id = Data_PO.Id;
            }
      
            this.PO_ExchangeRateAgreed = (sc.PurchaseOrderExternal.ExchangeCoverage != null ? sc.PurchaseOrderExternal.ExchangeCoverage.ExchangeRate : 0m);

            //SAles
            this.LastSaleDate = sc.LastSaleDate;
            this.DateLastPaidSale = sc.DateLastPaidSale;
            this.SaleCurrency_USD = sc.SaleCurrency_USD;
            this.TotalSales_USD_Weighted = sc.TotalSales_USD_Weighted;
            this.SaleCurrency_EUR = sc.SaleCurrency_EUR;
            this.TotalSales_EUR_Weighted = sc.TotalSales_EUR_Weighted;
            this.SaleCurrency_MXN = sc.SaleCurrency_MXN;
            this.TotalSales_MXN = sc.TotalSales_MXN;//Facturas venta - NC
            this.NumberOfSales = sc.NumberOfSales;
            this.TotalSalesPaidFull = sc.TotalSalesPaidFull;
            this.NumberPaidSales = sc.NumberPaidSales;
            this.AverageCollectionDays = sc.AverageCollectionDays;

            this.CostKG = sc.CostKG;
            this.CostTotalKG = sc.CostTotalKG;
            this.WeightedSalPriceKGMXN = sc.WeightedSalPriceKGMXN;


            this.Utility_percentage = sc.Utility_percentage;
            this.Utility_Money = sc.Utility_Money;
            this.UtilityKG = sc.UtilityKG;


            this.SaleQuantity = sc.SaleQuantity;
            this.Invoiced = sc.Invoiced;
            this.Charged = sc.Charged;

            this.SA_Quantity = sc.SA_Quantity;//kg (venta-nc)
            this.Adjustment = sc.Adjustment;//KG
            this.RemainingInventory = sc.RemainingInventory;

            this.Income_SubtotalMXN = sc.Income_SubtotalMXN;
            this.Income_TaxMXN = sc.Income_TaxMXN;
            this.Income_TotalMXN = sc.Income_TotalMXN;


            //this. SA_Tota
            //Otros gastos
            this.OE_SubtotalMXN = sc.OE_SubtotalMXN;
            this.OE_TaxMXN = sc.OE_TaxMXN;
            this.OE_TotalMXN = sc.OE_TotalMXN;
            //Seguro maritimo
            this.MI_SubtotalMXN = sc.MI_SubtotalMXN;
            this.MI_TaxMXN = sc.MI_TaxMXN;
            this.MI_TotalMXN = sc.MI_TotalMXN;
            //Costo de fionanciamientio
            this.FinanceIn = sc.FinanceIn;
            this.FinanceOut = sc.FinanceOut;

            this.FC_SubtotalMXN = sc.FC_SubtotalMXN;
            this.FC_TaxMXN = sc.FC_TaxMXN;
            this.FC_TotalMXN = sc.FC_TotalMXN;

            this.LossGain_Money = sc.LossGain_Money;
            this.CreatedDate = sc.Created_Date;


            //Costo de distribucion
            this.ValorKG_Mxn = sc.ValorKG_Mxn;
            this.DistributionCost_SubtotalMXN = sc.DistributionCost_SubtotalMXN;
            this.DistributionCost_TaxMXN = sc.DistributionCost_TaxMXN;
            this.DistributionCost_TotalMXN = sc.DistributionCost_TotalMXN;


            //seguro de credito
            this.CreditInsurance_TotalMXN = sc.CreditInsurance_TotalMXN;

            this.TotalCosts_MXN = this.OE_TotalMXN + this.MI_TotalMXN + this.FC_TotalMXN + this.LossGain_Money;

            this.EstimatedProfit = sc.ProfitEstimated;

            this.Buyer = sc.PurchaseOrderExternal.PurchaseOrders.FirstOrDefault().PurchaseOrderItem.FirstOrDefault().Buyers?.Name;
             
            if (sc.PurchaseOrderExternal.PurchaseOrders.FirstOrDefault().PPInvoiceOC.Any(w => !w.PPInvoice.Complement
                && !w.PPInvoice.CreditNote
                && !w.PPInvoice.Advance
                && !w.PPInvoice.Third_Parties))  
            if (sc.PurchaseOrderExternal.PurchaseOrders.FirstOrDefault().PPInvoiceOC.Where(w => !w.PPInvoice.Complement && !w.PPInvoice.CreditNote && !w.PPInvoice.Advance && !w.PPInvoice.Third_Parties).FirstOrDefault().PPInvoice.PPTransactionInvoice.Count() != 0)
                InvoicePaid = sc.PurchaseOrderExternal.PurchaseOrders.FirstOrDefault().PPInvoiceOC.Where(w => !w.PPInvoice.Complement && !w.PPInvoice.CreditNote && !w.PPInvoice.Advance && !w.PPInvoice.Third_Parties).FirstOrDefault().PPInvoice.PPTransactionInvoice.FirstOrDefault().BankTransaction.Date_Bank;

        }
        public Ledger_SummaryClosedContractsVM()
        {

        }

    }
}