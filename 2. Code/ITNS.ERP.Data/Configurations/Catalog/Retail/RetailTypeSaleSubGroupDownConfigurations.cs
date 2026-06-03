using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class RetailTypeSaleSubGroupDownConfigurations:  EntityTypeConfiguration<RetailTypeSaleSubGroupDown>
    {
        public RetailTypeSaleSubGroupDownConfigurations()
        {
            this.ToTable("Tb_Cat_RetailTypeSaleSubGroupDown");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.RetailTypeSaleId_FK,
                m.Cat_SubGroupId_FK
            }).IsUnique();

            this.HasRequired(m => m.RetailTypeSale)
              .WithMany(m => m.RetailTypeSaleSubGroupDown)
              .HasForeignKey(m => m.RetailTypeSaleId_FK);

            this.HasRequired(m => m.SubGroup)
             .WithMany(m => m.RetailTypeSaleSubGroupDown)
             .HasForeignKey(m => m.Cat_SubGroupId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
