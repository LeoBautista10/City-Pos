using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MonthlyClosureInvoicesConfigurations : EntityTypeConfiguration<MonthlyClosureInvoices>
    {
        public MonthlyClosureInvoicesConfigurations()
        {
            this.ToTable("Tb_Pln_MonthlyClosureInvoices");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.MonthlyClosure)
                .WithMany(m => m.MonthlyClosureInvoices)
                .HasForeignKey(m => m.Pln_MonthlyClosureId_FK);

            this.HasRequired(m => m.CFDI_Invoice)
                .WithMany(m => m.MonthlyClosureInvoices)
                .HasForeignKey(m => m.Tb_CFDI_InvoiceId_FK);

            this.Property(c => c.StandardCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RealCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Difference).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}