
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UserCompanyStructureConfigurations : EntityTypeConfiguration<UserCompanyStructure>
    {
        public UserCompanyStructureConfigurations()
        {
            this.ToTable("Tb_Admin_UserCompanyStructure");
            this.HasKey(m => new
            {
                m.Admin_UserId_FK
                ,m.Cat_CompanyStructureId_FK
            });

            this.HasRequired(c => c.User)
                .WithMany(c => c.UserCompanyStructure)
                .HasForeignKey(c => c.Admin_UserId_FK);

            this.HasRequired(c => c.CompanyStructure)
                .WithMany(c => c.UserCompanyStructure)
                .HasForeignKey(c => c.Cat_CompanyStructureId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}

