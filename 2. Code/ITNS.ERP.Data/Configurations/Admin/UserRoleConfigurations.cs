
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UserRoleConfigurations : EntityTypeConfiguration<UserRole>
    {
        public UserRoleConfigurations()
        {
            this.ToTable("Tb_Admin_UserRole");
            this.HasKey(m => new { m.Admin_UserId_FK, m.Admin_RoleId_FK });

            this.HasRequired(c => c.User)
                .WithMany(c => c.UserRole)
                .HasForeignKey(c => c.Admin_UserId_FK);

            this.HasRequired(c => c.Role)
                .WithMany(c => c.UserRole)
                .HasForeignKey(c => c.Admin_RoleId_FK);
        }
    }
}
