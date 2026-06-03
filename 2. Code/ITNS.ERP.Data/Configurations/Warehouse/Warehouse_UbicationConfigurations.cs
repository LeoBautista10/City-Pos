
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_UbicationConfigurations : EntityTypeConfiguration<Warehouse_Ubication>
    {
        public Warehouse_UbicationConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Ubication");
            this.HasKey(m => m.Id); 

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.Warehouse_Ubication)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);
             

            this.Property(u => u.Ubication_X).IsRequired();
            this.Property(u => u.Ubication_Y).IsRequired();
            this.Property(u => u.Ubication_Z).IsRequired();
             
            this.Property(c => c.Volume).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.In_use).IsRequired(); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}