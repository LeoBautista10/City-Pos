
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_TransactionInvoiceConfigurations : EntityTypeConfiguration<CFDI_TransactionInvoice>
    {
        public CFDI_TransactionInvoiceConfigurations()
        {
            this.ToTable("Tb_CFDI_TransactionInvoice");
            this.HasKey(m => new { m.Bk_BankTransactionId_FK, m.CFDI_InvoiceId_FK });

            this.HasRequired(c => c.BankTransaction)
                .WithMany(c => c.TransactionInvoice)
                .HasForeignKey(c => c.Bk_BankTransactionId_FK);

            this.HasRequired(c => c.Invoice)
                .WithMany(c => c.TransactionInvoice)
                .HasForeignKey(c => c.CFDI_InvoiceId_FK);

            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ToPay).IsOptional().HasPrecision(18, 6);
        }
    }
}
