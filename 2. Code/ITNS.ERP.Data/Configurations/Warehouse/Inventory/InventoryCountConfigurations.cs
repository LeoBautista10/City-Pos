
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryCountConfigurations : EntityTypeConfiguration<InventoryCount>
    {
        public InventoryCountConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryCount");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Inventory)
                .WithMany(a => a.InventoryCount)
                .HasForeignKey(a => a.Inv_InventoryId_FK);

            this.HasOptional(a => a.Warehouse_LotItem)
                .WithMany(a => a.InventoryCount)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);


            this.HasOptional(a => a.WarehouseItem)
                .WithMany(a => a.InventoryCount)
                .HasForeignKey(a => a.WHS_WarehouseItemId_FK);


            this.HasOptional(a => a.User_Count1)
                .WithMany(a => a.InventoryCount1)
                .HasForeignKey(a => a.UserId_FK_Count1);

            this.HasOptional(a => a.User_Count2)
                .WithMany(a => a.InventoryCount2)
                .HasForeignKey(a => a.UserId_FK_Count2);

            this.HasOptional(a => a.User_Count3)
                .WithMany(a => a.InventoryCount3)
                .HasForeignKey(a => a.UserId_FK_Count3);

            this.HasOptional(a => a.User_CountFinal)
                .WithMany(a => a.InventoryCountFinal)
                .HasForeignKey(a => a.UserId_FK_CountFinal);

            this.Property(u => u.Count1).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Date_Count1).IsOptional();
            this.Property(u => u.Count2).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Date_Count2).IsOptional();
            this.Property(u => u.Count3).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Date_Count3).IsOptional();
            this.Property(u => u.CountFinal).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Date_CountFinal).IsOptional();

            this.Property(u => u.Price).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Amount_DefectiveItem).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}