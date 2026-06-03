using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ExchangeCoverageConfigurations : EntityTypeConfiguration<ExchangeCoverage>
    {
        public ExchangeCoverageConfigurations()
        {
            this.ToTable("Tb_ExchangeCoverage");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);

            this.HasRequired(s => s.Company)
                .WithMany(c => c.ExchangeCoverage)
                .HasForeignKey(c => c.CompanyId_FK);

            this.HasRequired(s => s.Currency)
                .WithMany(c => c.ExchangeCoverage)
                .HasForeignKey(c => c.CurrencyId_FK);

           
            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Contract).HasMaxLength(25);
            this.Property(c => c.DateContract).IsRequired();
            this.Property(c => c.DueDate).IsRequired();
            this.Property(c => c.Observation).IsOptional().HasMaxLength(300);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
