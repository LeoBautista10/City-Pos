using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.ledger
{
    public class LedgerReportVM
    {
        public string StatustLedger_Txt { get; set; }
        public string PrefixFolio { get; set; }
        public DateTime CreateDate { get; set; }
        public string Provider { get; set; }
        public string Article { get; set; }
        public string Group { get; set; }
        public string Brand { get; set; }
        public string BuyerInitials { get; set; }
        public decimal ExchangeRatePO { get; set; }
        public decimal ExchangeRateInvoicePP { get; set; }
        public decimal UnitCostMNXKG { get; set; }
        public decimal OtherCost { get; set; }
        public decimal OtherCostUnitCostMNXKG { get; set; }
        public decimal AmountWarehouse { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal ProfitPertsentage { get; set; }
        public decimal ProfitKG { get; set; }
        public decimal EstimatedProfit { get; set; }
        public string CommentsReject { get; set; }

        public DateTime? DateClosePO { get; set; }
        public string _cfdisAdvanced { get; set; }
        public decimal TotalMNXSumCfdis { get; set; }
        public decimal TotalMNXPO { get; set; }
        public decimal TotalMNXSumCfdisP { get; set; }
        public decimal Total_MarineInsurance { get; set; }
        public decimal FinancingCost { get; set; }
        public decimal ValuePOExchangeCoverage { get; set; }
        public decimal Total_CreditInsure { get; set; }
        public decimal Profit { get; set; }

        public bool DistributionCostEnabled { get; set; }
        public decimal SubtotalDistributionCost { get; set; } = 0;
        public decimal DistributionCost { get; set; } = 0;
        public decimal DistributionCostParameter { get; set; }
        public bool EnableFinanceCost { get; set; } = false;
        public decimal FinanceCostIn { get; set; } = 0;
        public decimal FinanceCostOut { get; set; } = 0;


    }
}
