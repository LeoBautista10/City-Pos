using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_CardConfigurations : EntityTypeConfiguration<Trav_Card>
    {
        public Trav_CardConfigurations()
        {
            this.ToTable("Tb_Trav_Card");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.Trav_Card)
                .HasForeignKey(a => a.Cat_CompanyId_FK); 

            this.HasRequired(a => a.Account)
                .WithMany(a => a.Trav_Card)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasRequired(a => a.Department)
                .WithMany(a => a.Trav_Card)
                .HasForeignKey(a => a.Cat_DepartamentId_FK);
             
            this.HasRequired(a => a.User)
                .WithMany(a => a.Trav_Card)
                .HasForeignKey(a => a.Admin_UserId_FK);

            this.HasRequired(a => a.Manager)
                .WithMany(a => a.Trav_CardManager)
                .HasForeignKey(a => a.Admin_ManagerUserId_FK);

            this.HasOptional(a => a.AccountDD)
                .WithMany(a => a.Trav_CardDD)
                .HasForeignKey(a => a.Cat_AccountDDId_FK);

            this.HasOptional(a => a.AccountND)
                .WithMany(a => a.Trav_CardND)
                .HasForeignKey(a => a.Cat_AccountNDId_FK);


            this.Property(u => u.NoAccount).IsRequired();
            this.Property(u => u.Name).IsRequired();
            this.Property(a => a.Comments).HasMaxLength(300).IsOptional();
            this.Property(u => u.TypeDep).IsRequired();
            this.Property(u => u.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}