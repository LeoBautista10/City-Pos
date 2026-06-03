using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_TypeExpenseConfigurations : EntityTypeConfiguration<Trav_TypeExpense>
    {
        public Trav_TypeExpenseConfigurations()
        {
            this.ToTable("Tb_Trav_TypeExpense");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Company)
                .WithMany(a => a.Trav_TypeExpense)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.HasRequired(a => a.Account)
                .WithMany(a => a.Trav_TypeExpense)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(a => a.AccountND)
                .WithMany(a => a.Trav_TypeExpenseND)
                .HasForeignKey(a => a.Cat_AccountNDId_FK);


            this.Property(u => u.Code).IsRequired();
            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.TypeDep).IsRequired();
            this.Property(u => u.Days).IsRequired();

            this.Property(u => u.RulesNational).IsRequired().HasPrecision(18, 6); 
            this.Property(u => u.RulesForeign).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.Comments).HasMaxLength(300).IsOptional();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}