
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RoleMenuConfigurations : EntityTypeConfiguration<RoleMenu>
    {
        public RoleMenuConfigurations()
        {
            this.ToTable("Tb_Admin_RoleMenu");
            this.HasKey(m => new { m.Admin_RoleId_FK, m.Admin_MenuId_FK });

            this.HasRequired(m => m.Menu)
                .WithMany(m => m.RoleMenu)
                .HasForeignKey(m => m.Admin_MenuId_FK);

            this.HasRequired(m => m.Roles)
                .WithMany(m => m.RoleMenu)
                .HasForeignKey(m => m.Admin_RoleId_FK);

            this.Property(u => u.Write).IsRequired();
            this.Property(u => u.Edit).IsRequired();
            this.Property(u => u.Detail).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}
