
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseDeviceConfigurations : EntityTypeConfiguration<WarehouseDevice>
    {
        public WarehouseDeviceConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseDevice");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.WHS_WarehouseId_FK
                ,
                m.Cat_DeviceId_FK
            }).IsUnique();

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.WarehouseDevice)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.Device)
                .WithMany(a => a.WarehouseDevice)
                .HasForeignKey(a => a.Cat_DeviceId_FK);
             
        }
    }
}