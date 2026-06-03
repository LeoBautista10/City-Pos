using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_ExpensePOConfigurations : EntityTypeConfiguration<Kpi_ExpensePO>
    {
        public Kpi_ExpensePOConfigurations()
        {
            this.ToTable("Tb_Kpi_ExpensePO");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.User)
          .WithMany(a => a.Kpi_ExpensePO)
          .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Kpi_Expense)
          .WithMany(a => a.Kpi_ExpensePO)
          .HasForeignKey(a => a.Kpi_ExpenseId_FK);

            this.HasRequired(a => a.PurchaseOrder)
          .WithMany(a => a.Kpi_ExpensePO)
          .HasForeignKey(a => a.PurchaseOrderId_FK);

            this.Property(u => u.TotalKG).IsRequired();
            this.Property(u => u.TotalExpense).IsRequired();
            this.Property(u => u.ExpenseKG).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
