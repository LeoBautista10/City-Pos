using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ConfigurationLedgerLMXConfigurations: EntityTypeConfiguration<ConfigurationLedgerLMX>
    {
        public ConfigurationLedgerLMXConfigurations()
        {
            this.ToTable("Tb_Cat_ConfigurationLedgerLMX");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.ConfigurationLedgerLMX)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.Property(a => a.EnableDistributionCost).IsRequired();
            this.Property(a => a.DistributionCost).IsRequired().HasPrecision(18,2);
            this.Property(a => a.EnableFinanceCost).IsRequired();
            this.Property(a => a.FinanceCostIn).IsRequired().HasPrecision(18, 2);
            this.Property(a => a.FinanceCostOut).IsRequired().HasPrecision(18, 2);

        }
    }
}
