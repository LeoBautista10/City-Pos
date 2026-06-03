using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_ParametersSalesExpensesAndAdmonVM
    {
        public decimal SellingExpense { get; set; }
        public decimal AdmonExpense { get; set; }
        public decimal OtherExpense { get; set; }
        public decimal FinancialExpense { get; set; }
        public decimal DesiredProfit { get; set; }
        public decimal FinancingRate { get; set; }

        public RQ_ParametersSalesExpensesAndAdmonVM(RequestQuotationParametersSalesExpensesAndAdmon rqsa)
        {
            this.SellingExpense = rqsa.SellingExpense;
            this.AdmonExpense = rqsa.AdmonExpenses;
            this.OtherExpense = rqsa.OtherExpenses;
            this.FinancialExpense = rqsa.FinancialExpenses;
            this.DesiredProfit = rqsa.DesiredProfit;
            this.FinancingRate = rqsa.FinancingRate;
        }

        public RQ_ParametersSalesExpensesAndAdmonVM() 
        {
            this.SellingExpense = 1;
            this.AdmonExpense = 1;
            this.OtherExpense = 1;
            this.FinancialExpense = 1;
            this.DesiredProfit = 1;
            this.FinancingRate = 1;
        }
    }
}