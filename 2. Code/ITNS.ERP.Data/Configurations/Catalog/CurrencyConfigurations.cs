
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CurrencyConfigurations : EntityTypeConfiguration<Currency>
    {
        public CurrencyConfigurations()
        {
            this.ToTable("Tb_Cat_Currency");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Code).IsUnique();

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}