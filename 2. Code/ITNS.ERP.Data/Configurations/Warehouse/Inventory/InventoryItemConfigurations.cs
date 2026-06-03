
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryItemConfigurations : EntityTypeConfiguration<InventoryItem>
    {
        public InventoryItemConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.InventoryItem)
                .HasForeignKey(a => a.Inv_InventoryId_FK);

            this.HasOptional(a => a.Warehouse_LotItem_Original)
                .WithMany(a => a.InventoryItem_Original)
                .HasForeignKey(a => a.WHS_WarehouseLotItem_OriginalId_FK);

            this.HasOptional(a => a.Warehouse_LotItem_Parent)
                .WithMany(a => a.InventoryItem_Parent)
                .HasForeignKey(a => a.WHS_WarehouseLotItem_ParentId_FK);


            this.HasOptional(a => a.WarehouseItem)
                .WithMany(a => a.InventoryItem)
                .HasForeignKey(a => a.WHS_WarehouseItemId_FK);

            this.Property(u => u.CurrentQuantity).IsRequired().HasPrecision(18, 6);


            this.Property(u => u.NoSerie).IsOptional();
            this.Property(u => u.IsAddSerie).IsRequired();
            this.Property(a => a.SeriesFoundInAnotherWarehouse).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}