using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SummaryClosedContracts : CommonTableTrackingWithId
    {
        public int Cat_CompanyId_FK { get; set; }

        //PO
        public int PurchaseOrderExternalId_FK { get; set; }
        public int ArticleId_FK { get; set; }
        public int PO_CurrencyId_FK { get; set; }
        public decimal PO_ExchangeRate { get; set; }
        public int PO_UnitMeasurementId_FK { get; set; }
        public decimal PO_Quantity { get; set; }
        public decimal PO_Total { get; set; }
        public decimal PO_SubtotalMXN { get; set; }
        public decimal PO_TaxMXN { get; set; }
        public decimal PO_TotalMXN { get; set; }
        
        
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
        //pedida ganancia perdiaria
        public decimal LossGain_Money { get; set; }

        ///seguro de credito
        public decimal CreditInsurance_SubtotalMXN { get; set; }
        public decimal CreditInsurance_TaxMXN { get; set; }
        public decimal CreditInsurance_TotalMXN { get; set; }


        public decimal ProfitEstimated { get; set; }



        ///Costo de distribucion 
        public decimal ValorKG_Mxn { get; set; }
        public decimal DistributionCost_SubtotalMXN { get; set; }
        public decimal DistributionCost_TaxMXN { get; set; }
        public decimal DistributionCost_TotalMXN { get; set; }


        public Company Company { get; set; }
        public PurchaseOrderExternal PurchaseOrderExternal { get; set; }
        public Article Article { get; set; }
        public UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
        public Currency Currency { get; set; }
        

        
    


    }
}
