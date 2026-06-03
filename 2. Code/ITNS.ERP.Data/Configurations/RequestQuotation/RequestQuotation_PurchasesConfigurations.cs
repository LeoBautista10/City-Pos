using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationPurchasesConfigurations : EntityTypeConfiguration<RequestQuotationPurchases>
    {
        public RequestQuotationPurchasesConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Purchase");
            this.HasKey<int>(m => m.RequestQuotationID_FK); 

            this.Property(m => m.Observation).IsRequired().HasMaxLength(250);
            this.Property(m => m.ExchangeRate).IsOptional().HasPrecision(18, 6);
            this.Property(m => m.ExchangeRateDate).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

