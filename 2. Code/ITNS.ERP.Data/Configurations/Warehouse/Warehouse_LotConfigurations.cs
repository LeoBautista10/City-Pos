
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_LotConfigurations : EntityTypeConfiguration<Warehouse_Lot>
    {
        public Warehouse_LotConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Lot");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.WarehouseItem)
                .WithMany(a => a.Warehouse_Lot)
                .HasForeignKey(a => a.WHS_WarehouseItemId_FK);

            this.HasOptional(m => m.Warehouse_LotPallet)
              .WithRequired(m => m.Warehouse_Lot);

            this.Property(u => u.Lot).IsRequired();
            this.Property(u => u.TemporaryImport).IsRequired();
            this.Property(u => u.UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.IntegratedCost).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}