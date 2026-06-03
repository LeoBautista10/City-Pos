
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryConfigurations : EntityTypeConfiguration<Inventory>
    {
        public InventoryConfigurations()
        {
            this.ToTable("Tb_Inv_Inventory");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.WHS_WarehouseId_FK
                ,m.Folio
                ,m.Sys_TypeInventoryId_FK
            }).IsUnique();

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.Inventory)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.InventoryStatus)
                .WithMany(a => a.Inventory)
                .HasForeignKey(a => a.Sys_InventoryStatusId_FK);

            this.HasRequired(a => a.TypeInventory)
                .WithMany(a => a.Inventory)
                .HasForeignKey(a => a.Sys_TypeInventoryId_FK);


            this.HasOptional(a => a.ArqueosInicio)
              .WithMany(a => a.InventoryArqueosInicio)
              .HasForeignKey(a => a.ArqueoInicioId_FK);

            this.HasOptional(a => a.ArqueosFin)
              .WithMany(a => a.InventoryArqueosFin)
              .HasForeignKey(a => a.ArqueoFinId_FK);


            this.HasRequired(a => a.User)
               .WithMany(a => a.Inventory)
               .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.IsCkecked).IsRequired();

            this.Property(u => u.PriceTotalOrginal).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.PriceTotalNew).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.MaximumAdjust_Audit).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}