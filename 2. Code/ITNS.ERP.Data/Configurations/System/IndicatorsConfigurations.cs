
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using ITNS.ERP.Model;


namespace ITNS.ERP.Data.Configurations
{
    public class IndicatorsConfigurations:EntityTypeConfiguration<Indicators>
    {
        public IndicatorsConfigurations()
        {

            this.ToTable("Tb_Sys_Indicators");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
               .WithMany(a => a.Indicators)
               .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.KPIS_Areas)
                .WithMany(a => a.Indicators)
                .HasForeignKey(a => a.KPIS_AreasId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.AscendingCalculation).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
