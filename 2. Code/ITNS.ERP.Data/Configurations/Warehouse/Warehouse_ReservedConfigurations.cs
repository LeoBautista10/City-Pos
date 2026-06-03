
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_ReservedConfigurations : EntityTypeConfiguration<Warehouse_Reserved>
    {
        public Warehouse_ReservedConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Reserved");
            this.HasKey(m => m.WHS_WarehouseLotItemId_FK);

            //this.HasRequired(a => a.Warehouse_LotItem)
            //    .WithMany(a => a.Warehouse_Reserved)
            //    .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);
            
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}