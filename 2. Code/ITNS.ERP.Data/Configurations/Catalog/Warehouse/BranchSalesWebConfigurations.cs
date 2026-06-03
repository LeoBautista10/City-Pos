using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class BranchSalesWebConfigurations : EntityTypeConfiguration<BranchSalesWeb>
    {
        public BranchSalesWebConfigurations() {
            this.ToTable("Tb_Cat_BranchSalesWeb");
            this.HasKey(m => m.Id);
            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.BranchSalesWeb)
                .HasForeignKey(a=> a.Cat_WarehouseId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
