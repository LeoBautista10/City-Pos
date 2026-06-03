
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryWHS_ItemConfiguations : EntityTypeConfiguration<InventoryWHS_Item>
    {
        public InventoryWHS_ItemConfiguations()
        {
            this.ToTable("Tb_InventoryWHS_Item");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Inventory)
              .WithMany(a => a.InventoryWHS_Item)
              .HasForeignKey(a => a.Inv_InventoryId_FK);



            this.HasRequired(a => a.WarehouseItem)
              .WithMany(a => a.InventoryWHS_Item)
              .HasForeignKey(a => a.WHS_ItemId_Fk);

            this.Property(u => u.CurrentQuantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
