
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UserGroupConfigurations : EntityTypeConfiguration<UserGroup>
    {
        public UserGroupConfigurations()
        {
            this.ToTable("Tb_Admin_UserGroup");
            this.HasKey(m => new
            {
                m.Admin_UserId_FK
               ,
                m.Tb_Cat_GroupId_FK
            });
            this.HasRequired(c => c.User)  
               .WithMany(c => c.UserGroup)  
               .HasForeignKey(c => c.Admin_UserId_FK);  

            this.HasRequired(c => c.Group)
                .WithMany(c => c.UserGroup)
                .HasForeignKey(c => c.Tb_Cat_GroupId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}
