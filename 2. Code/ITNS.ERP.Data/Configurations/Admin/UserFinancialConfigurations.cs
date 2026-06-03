
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class UserFinancialConfigurations : EntityTypeConfiguration<UserFinancial>
    {
        public UserFinancialConfigurations()
        {
            this.ToTable("Tb_Admin_UserFinancial");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Adm_UserId_FK
                ,
                m.Cat_FinancialId_FK
            }).IsUnique();

            this.HasRequired(a => a.User)
                .WithMany(a => a.UserFinancial)
                .HasForeignKey(a => a.Adm_UserId_FK);

            this.HasRequired(a => a.Financial)
                .WithMany(a => a.UserFinancial)
                .HasForeignKey(a => a.Cat_FinancialId_FK);

            this.Property(u => u.Credential).IsRequired();

        }
    }
}