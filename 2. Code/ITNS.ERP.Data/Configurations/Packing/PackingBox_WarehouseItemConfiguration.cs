
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PackingBox_WarehouseItemConfiguration : EntityTypeConfiguration<PackingBox_WarehouseItem>
    {
        public PackingBox_WarehouseItemConfiguration()
        {
            this.ToTable("Tb_PB_PackingBox_WarehouseItem");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.PackingBox)
                .WithMany(c => c.PackingBox_WarehouseItem)
                .HasForeignKey(c => c.PB_PackingBoxId_FK);

            this.HasRequired(c => c.Warehouse_LotItem)
                .WithMany(c => c.PackingBox_WarehouseItem)
                .HasForeignKey(c => c.WHS_WarehouseLotItemId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}