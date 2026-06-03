using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class BankTransactionBranchConfigurations : EntityTypeConfiguration<BankTransactionBranch>
    {
        public BankTransactionBranchConfigurations()
        {
            this.ToTable("Tb_BK_BankTransactionBranch");
            this.HasKey(m => new { m.Bank_FileId_FK, m.War_WarehouseId_FK });


            this.HasRequired(a => a.Bank_File)
                 .WithMany(a => a.BankTransactionBranch)
                 .HasForeignKey(a => a.Bank_FileId_FK);

            this.HasRequired(a => a.Branch)
                 .WithMany(a => a.BankTransactionBranch)
                 .HasForeignKey(a => a.War_WarehouseId_FK);

            this.Property(u => u.Expense_Amount).IsRequired(); 
             
        }
    }
}
