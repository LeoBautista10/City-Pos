using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_ThicknessesConfigurations : EntityTypeConfiguration<Warehouse_Thicknesses>
    {
        public Warehouse_ThicknessesConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Thicknesses");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.WHS_WarehouseLotItemId_FK
                ,m.DcW_DocumentWarehouseId_FK
            }).IsUnique();

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.Warehouse_Thicknesses)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.HasRequired(a => a.DocumentWarehouse)
                .WithMany(a => a.Warehouse_Thicknesses)
                .HasForeignKey(a => a.DcW_DocumentWarehouseId_FK);

            this.Property(u => u.Plates).IsRequired();
            this.Property(u => u.PlatesToRead).IsRequired();
            this.Property(u => u.ToleranceA).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ToleranceB).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.MachineName).IsOptional().HasMaxLength(50);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
