
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class POConsignacionLogItemConfiguration : EntityTypeConfiguration<POConsignacionLogItem>
    {
        public POConsignacionLogItemConfiguration()
        {
            this.ToTable("Tb_PO_ConsignacionLogItem");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.POConsignacionLog)
                .WithMany(m => m.POConsignacionLogItem)
                .HasForeignKey(m => m.POConsignacionLogId);

            this.HasRequired(m => m.PurchaseOrderItem)
                .WithMany(m => m.POConsignacionLogItem)
                .HasForeignKey(m => m.PurchaseOrderItemId);

            this.Property(u => u.Last_UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.new_UnitCost).IsRequired().HasPrecision(18, 6); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}