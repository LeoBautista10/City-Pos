using ITNS.ERP.Model;

using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class RetailTypeSaleGroupOneDownConfigurations : EntityTypeConfiguration<RetailTypeSaleGroupOneDown>
    {

        public RetailTypeSaleGroupOneDownConfigurations()
        {
            this.ToTable("Tb_Cat_RetailTypeSaleGroupOneDown");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.RetailTypeSaleId_FK,
                m.Cat_GroupId_FK
            }).IsUnique();

            this.HasRequired(m => m.RetailTypeSale)
              .WithMany(m => m.RetailTypeSaleGroupOneDown)
              .HasForeignKey(m => m.RetailTypeSaleId_FK);

            this.HasRequired(m => m.Group)
             .WithMany(m => m.RetailTypeSaleGroupOneDown)
             .HasForeignKey(m => m.Cat_GroupId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }

    }
}
