namespace ITNS.ERP.Model
{
    public class RequestQuotationParametersSalesExpensesAndAdmon:CommonCat
    {
        public RequestQuotationParametersSalesExpensesAndAdmon() { }

        public decimal SellingExpense { get; set; }
        public decimal AdmonExpenses { get; set; }
        public decimal OtherExpenses { get; set; } 
        public decimal FinancialExpenses { get; set; }
        public decimal DesiredProfit { get; set; }
        public decimal FinancingRate { get; set; }

        public virtual User RQ_User_Create { get; set; }
        public virtual User RQ_User_Modified { get; set; }
    }
}
