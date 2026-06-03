using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationParametersSalesExpensesAndAdmonConfigurations : EntityTypeConfiguration<RequestQuotationParametersSalesExpensesAndAdmon>
    {
        public RequestQuotationParametersSalesExpensesAndAdmonConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_ParametersSalesExpensesAndAdmon");
            this.HasKey<int>(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
            });

            this.HasRequired(c => c.RQ_User_Create)
                .WithMany(c => c.RQ_ParamSaleExAdmon_Create)
                .HasForeignKey(c => c.Created_User);

            this.HasRequired(c => c.RQ_User_Modified)
                .WithMany(c => c.RQ_ParamSaleExAdmon_Modified)
                .HasForeignKey(c => c.Modified_User);

            this.Property(m => m.SellingExpense).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.AdmonExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.OtherExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.FinancialExpenses).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.DesiredProfit).IsRequired().HasPrecision(18, 6);
            this.Property(m => m.FinancingRate).IsRequired().HasPrecision(18, 6);


            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

