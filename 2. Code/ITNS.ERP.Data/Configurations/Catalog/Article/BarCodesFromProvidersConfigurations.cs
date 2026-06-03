using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class BarCodesFromProvidersConfigurations: EntityTypeConfiguration<BarCodesFromProviders>
    {
        public BarCodesFromProvidersConfigurations()
        {
            this.ToTable("Tb_Cat_BarCodesFromProviders");
            this.HasKey(m => m.Id);
            this.HasIndex(m =>m.Code).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.BarCodesFromProviders)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(a => a.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(20);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
