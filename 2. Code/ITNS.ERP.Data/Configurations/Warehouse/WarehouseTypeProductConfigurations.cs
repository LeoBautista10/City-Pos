
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseTypeProductConfigurations : EntityTypeConfiguration<WarehouseTypeProduct>
    {
        public WarehouseTypeProductConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseTypeProduct");
            this.HasKey(m => new
            {
                m.WHS_WarehouseId_FK
                ,m.Sys_TypeProductId_FK
            });

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.WarehouseTypeProduct)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.TypeProduct)
                .WithMany(a => a.WarehouseTypeProduct)
                .HasForeignKey(a => a.Sys_TypeProductId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
