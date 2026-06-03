using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class BranchTypeSalesConfigurations: EntityTypeConfiguration<BranchTypeSales>
    {
        public BranchTypeSalesConfigurations()
        {
            this.ToTable("Tb_Cat_BranchTypeSales");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Whs_BranchId_FK,
                m.Cat_Retail_TypeSaleId_FK
            }).IsUnique();

            this.HasRequired(m => m.Warehouse)
                .WithMany(m => m.BranchTypeSales)
                .HasForeignKey(m => m.Whs_BranchId_FK);

            this.HasRequired(m => m.RetailTypeSale)
                .WithMany(m => m.BranchTypeSales)
                .HasForeignKey(m => m.Cat_Retail_TypeSaleId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
