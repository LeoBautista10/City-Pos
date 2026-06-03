using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Kpi_ExpenseConfigurations : EntityTypeConfiguration<Kpi_Expense>
    {
        public Kpi_ExpenseConfigurations()
        {
            this.ToTable("Tb_Kpi_Expense");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.User)
           .WithMany(a => a.Kpi_Expense)
           .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Year).IsRequired();
            this.Property(u => u.ExpenseAmount).IsRequired();
            this.Property(u => u.SaleAmount).IsRequired();
            this.Property(u => u.InventoryAmount).IsRequired();
            this.Property(u => u.TransitAmount).IsRequired();
            this.Property(u => u.TotalNotApply).IsRequired();
            this.Property(u => u.TotalSinPO).IsRequired();
            this.Property(u => u.TotalOtherPol).IsRequired();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
