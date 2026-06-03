
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ExchangeRateHistoricConfigurations : EntityTypeConfiguration<ExchangeRateHistoric>
    {
        public ExchangeRateHistoricConfigurations()
        {
            this.ToTable("Tb_ExchangeRate_Historic");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Currency)
                .WithMany(c => c.ExchangeRateHistoric)
                .HasForeignKey(s => s.CurrencyId_FK);

            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}