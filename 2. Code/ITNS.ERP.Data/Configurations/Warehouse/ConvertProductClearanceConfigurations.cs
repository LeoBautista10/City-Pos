using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class ConvertProductClearanceConfigurations : EntityTypeConfiguration<ConvertProductClearance>
    {
        public ConvertProductClearanceConfigurations()
        {
            this.ToTable("Tb_WHS_ConvertProductClearance");
            this.HasKey(m => m.Id);
            
            this.HasIndex(m => new { m.Folio, m.CompanyId_FK});

            this.HasRequired(a => a.User)
            .WithMany(a => a.ConvertProductClearance)
            .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Company)
                  .WithMany(a => a.ConvertProductClearance)
                  .HasForeignKey(a => a.CompanyId_FK);

            this.HasRequired(a => a.ItemOrigin)
              .WithMany(a => a.ConvertProductClearanceOrigin)
              .HasForeignKey(a => a.ItemOriginId_FK);

            this.HasRequired(a => a.ItemDestination)
                 .WithMany(a => a.ConvertProductClearanceDestination)
                 .HasForeignKey(a => a.ItemDestinationId_FK);
            this.Property(u => u.Comments).HasMaxLength(300).IsOptional();

            this.Property(u => u.TotalItems).HasPrecision(18,2).IsRequired();
            this.Property(u => u.NewAverageCost).HasPrecision(18, 2).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
