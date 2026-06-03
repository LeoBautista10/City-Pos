using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
public class WarehouseRolesInChargeConfigurations : EntityTypeConfiguration<WarehouseRolesInCharge>
    {
        public WarehouseRolesInChargeConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseRolesInCharge");
            this.HasKey(m => new
            {
                m.WHS_WarehouseId_FK
                ,
                m.Sys_RoleId_FK
            });

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.WarehouseRolesInCharge)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.Roles)
                .WithMany(a => a.WarehouseRolesInCharge)
                .HasForeignKey(a => a.Sys_RoleId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
