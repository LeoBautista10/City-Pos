
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AccountItemTypeConfigurations : EntityTypeConfiguration<AccountItemType>
    {
        public AccountItemTypeConfigurations()
        {
            this.ToTable("Tb_Cat_AccountItemType");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.AccountItemType)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}