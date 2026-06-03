using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class RolesByTimeConfigurations : EntityTypeConfiguration<RolesByTime>
    {
        public RolesByTimeConfigurations()
        {
            this.ToTable("Tb_Admin_RolesByTime");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Roles)
                .WithMany(a => a.RolesByTime)
                .HasForeignKey(a => a.RolesId_Fk);

            this.Property(u => u.Description).IsOptional();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.StartTime).IsRequired();
            this.Property(u => u.EndTime).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
