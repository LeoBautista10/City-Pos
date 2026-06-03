
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPTransactionDevolutionConfigurations : EntityTypeConfiguration<PPTransactionDevolution>
    {
        public PPTransactionDevolutionConfigurations()
        {
            this.ToTable("Tb_PP_TransactionDevolution");
            this.HasKey(m => new { m.Bk_BankTransactionId_FK, m.PP_InvoiceId_FK });

            this.HasRequired(c => c.BankTransaction)
                .WithMany(c => c.PPTransactionDevolution)
                .HasForeignKey(c => c.Bk_BankTransactionId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPTransactionDevolution)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Advance).IsRequired();
        }
    }
}
