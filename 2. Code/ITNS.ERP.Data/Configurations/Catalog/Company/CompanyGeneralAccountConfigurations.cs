
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyGeneralAccountConfigurations : EntityTypeConfiguration<CompanyGeneralAccount>
    {
        public CompanyGeneralAccountConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyGeneralAccount");
            this.HasKey(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Sys_GeneralAccountId_FK
            });

            this.HasRequired(a => a.Company)
                .WithMany(a => a.CompanyGeneralAccount)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.GeneralAccount)
                .WithMany(a => a.CompanyGeneralAccount)
                .HasForeignKey(a => a.Sys_GeneralAccountId_FK);

            this.HasRequired(a => a.Account)
                .WithMany(a => a.CompanyGeneralAccount)
                .HasForeignKey(a => a.Cat_AccountId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
