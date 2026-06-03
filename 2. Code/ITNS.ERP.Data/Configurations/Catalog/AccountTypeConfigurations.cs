
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AccountTypeConfigurations : EntityTypeConfiguration<AccountType>
    {
        public AccountTypeConfigurations()
        {
            this.ToTable("Tb_Cat_AccountType");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.AccountType)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasRequired(m => m.AccountItemType)
                .WithMany(m => m.AccountType)
                .HasForeignKey(m => m.Cat_AccountItemTypeId_FK);


            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}