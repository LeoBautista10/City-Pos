
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AccountConfigurations : EntityTypeConfiguration<Account>
    {
        public AccountConfigurations()
        {
            this.ToTable("Tb_Cat_Account");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Company)
                .WithMany(m => m.Account)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasOptional(m => m.ParentAccount)
                .WithMany(m => m.ChildrenAccount)
                .HasForeignKey(m => m.Cat_Account_ParentId_FK);

            this.HasOptional(m => m.User)
                .WithMany(m => m.Account)
                .HasForeignKey(m => m.ResponsibleUserId);

            this.HasOptional(m => m.AccountGroup)
                .WithMany(m => m.Account)
                .HasForeignKey(m => m.Cat_AccountGroupId_FK);

            this.Property(u => u.Position1).IsRequired().HasMaxLength(5);
            this.Property(u => u.Position2).IsRequired().HasMaxLength(5);
            this.Property(u => u.Position3).IsRequired().HasMaxLength(5);
            this.Property(u => u.Position4).IsRequired().HasMaxLength(5);
            this.Property(u => u.Description).IsRequired().HasMaxLength(300);
            this.Property(u => u.Type).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.CenterCost).IsRequired();
            this.Property(u => u.InitialBalance).IsOptional().HasPrecision(18, 4);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}