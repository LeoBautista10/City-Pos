namespace ITNS.ERP.Model
{
    public class RequestQuotationQuoter : CommonTableTracking
    {
        public RequestQuotationQuoter() { }

        public int RequestQuotationId_FK { get; set; }
        public decimal TotalCostProduction { get; set; }
        public decimal SellingExpense { get; set; }
        public decimal SellingExpensePercentage { get; set; }
        public decimal AdmonExpenses { get; set; }
        public decimal AdmonExpensesPercentage { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal OtherExpensesPercentage { get; set; }
        public decimal FinancialExpenses { get; set; }
        public decimal FinancialExpensesPercentage { get; set; }
        public decimal TotalExpensesSalesAdmon { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalUnitCost { get; set; }
        public int CreditDays { get; set; }
        public decimal FinancingRate { get; set; }
        public decimal CostFinancing { get; set; }
        public decimal DesiredProfit { get; set; }
        public decimal MonthlyValueProject { get; set; }
        public decimal MonthlyProfitProject { get; set; }
        public decimal UnitSellingPrice { get; set; }
        public decimal? UnitSellingPriceUSD { get; set; }
        public decimal? Max { get; set; }
        public decimal? Min { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
