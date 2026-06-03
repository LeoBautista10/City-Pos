
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPFactoringConfigurations : EntityTypeConfiguration<PPFactoring>
    {
        public PPFactoringConfigurations()
        {
            this.ToTable("Tb_PP_Factoring");
            this.HasKey(m => new { m.CFDI_InvoiceId_FK, m.PP_InvoiceId_FK });

            this.HasRequired(c => c.CFDI_Invoice)
                .WithMany(c => c.PPFactoring)
                .HasForeignKey(c => c.CFDI_InvoiceId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPFactoring)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
        }
    }
}
