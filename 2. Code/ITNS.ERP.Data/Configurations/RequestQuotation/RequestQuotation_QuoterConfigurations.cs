using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationQuoterConfigurations : EntityTypeConfiguration<RequestQuotationQuoter>
    {
        public RequestQuotationQuoterConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Quoter");
            this.HasKey<int>(m => m.RequestQuotationId_FK); 

            this.Property(m => m.TotalCostProduction).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.SellingExpense).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.SellingExpensePercentage).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.AdmonExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.AdmonExpensesPercentage).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.OtherExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.OtherExpensesPercentage).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.FinancialExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.FinancialExpensesPercentage).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.TotalExpensesSalesAdmon).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.TotalCost).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.TotalUnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.CreditDays).IsRequired();
            this.Property(m => m.CostFinancing).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.DesiredProfit).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.MonthlyValueProject).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.MonthlyProfitProject).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.UnitSellingPrice).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.UnitSellingPriceUSD).IsOptional().HasPrecision(18, 6);
            this.Property(m => m.FinancingRate).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.Max).IsOptional().HasPrecision(18, 6);
            this.Property(m => m.Min).IsOptional().HasPrecision(18, 6);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

