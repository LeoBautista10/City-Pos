using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WinLostHistoryConfigurations : EntityTypeConfiguration<WinLostHistory>
    {
        public WinLostHistoryConfigurations()
        {
            this.ToTable("Tb_Re_WinLostHistory");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);

            this.HasOptional(s => s.Currency)
                .WithMany(c => c.WinLostHistory)
                .HasForeignKey(c => c.CurrencyId_FK);

            this.Property(c => c.Win_Customer).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Win_Provider).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Lost_Customer).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Lost_Provider).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.DateEnd).IsRequired();
              
            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
