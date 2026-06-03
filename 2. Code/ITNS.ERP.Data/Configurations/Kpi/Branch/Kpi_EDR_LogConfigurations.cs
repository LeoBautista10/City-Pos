using System;
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_EDR_LogConfigurations : EntityTypeConfiguration<Kpi_EDR_Log>
    {
        public Kpi_EDR_LogConfigurations()
        {
            this.ToTable("Tb_Kpi_EDR_Log");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.CompanyId_FK);

            this.HasRequired(a => a.Branch)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.War_WarehouseId_FK);

            this.HasOptional(a => a.RetailTypeSale)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.Sys_RetailTypeSaleId_FK);

            this.HasOptional(a => a.SubGroup)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.Cat_SubGroupId_FK); 

            this.HasOptional(a => a.ThirdGroup)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.Cat_ThirdGroupId_FK); 

            this.HasOptional(a => a.TypeInvoiceProvider)
               .WithMany(a => a.Kpi_EDR_Log)
               .HasForeignKey(a => a.Cat_TypeInvoiceProviderId_FK);

            this.Property(u => u.TypeEDR).IsRequired();
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalAV).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalOC).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Quantity).IsOptional().HasPrecision(18, 6);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
