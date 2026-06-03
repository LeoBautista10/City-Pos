using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_BranchExpenseConfigurations : EntityTypeConfiguration<Kpi_BranchExpense>
    {
        public Kpi_BranchExpenseConfigurations()
        {
            this.ToTable("Tb_Kpi_BranchExpense");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.Branch)
               .WithMany(a => a.Kpi_BranchExpense)
               .HasForeignKey(a => a.War_WarehouseId_FK);

            this.HasRequired(a => a.TypeInvoiceProvider)
               .WithMany(a => a.Kpi_BranchExpense)
               .HasForeignKey(a => a.Sys_TypeInvoiceProviderId_FK);

            this.Property(u => u.Date_Expense).IsRequired();
            this.Property(u => u.Expense_Amount).IsRequired();
            this.Property(u => u.Comment).IsOptional();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
