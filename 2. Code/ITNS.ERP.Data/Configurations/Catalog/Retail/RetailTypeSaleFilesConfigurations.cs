using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class RetailTypeSaleFilesConfigurations : EntityTypeConfiguration<RetailTypeSaleFiles>
    {
        public RetailTypeSaleFilesConfigurations()
        {
            this.ToTable("Tb_Cat_RetailTypeSaleFiles");
            this.HasKey(m => m.Id);

        

            this.HasRequired(m => m.RetailTypeSale)
                .WithMany(m => m.RetailTypeSaleFiles)
                .HasForeignKey(m => m.RetailTypeSaleId_FK);

            this.HasRequired(m => m.RetailTypeFiles)
                .WithMany(m => m.RetailTypeSaleFiles)
                .HasForeignKey(m => m.RetailTypeFilesId_Fk);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
