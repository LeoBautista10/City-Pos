using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_InvoiceConfigurations : EntityTypeConfiguration<Trav_Invoice>
    {
        public Trav_InvoiceConfigurations()
        {
            this.ToTable("Tb_Trav_Invoice");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Trav_Invoice)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.Trav_Invoice)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasRequired(a => a.Trav_TypeExpense)
                .WithMany(a => a.Trav_Invoice)
                .HasForeignKey(a => a.Trav_TypeExpenseId_FK);

            this.Property(u => u.Folio).IsOptional();
            this.Property(u => u.ProviderRFC).IsOptional();
            this.Property(u => u.ProviderName).IsRequired();
            this.Property(u => u.UUID).IsOptional();
            this.Property(u => u.Subtotal).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.InvoiceDate).IsRequired();
            this.Property(u => u.Days).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}