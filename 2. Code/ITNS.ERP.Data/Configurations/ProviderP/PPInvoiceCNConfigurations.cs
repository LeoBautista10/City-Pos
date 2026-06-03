
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceCNConfigurations : EntityTypeConfiguration<PPInvoiceCN>
    {
        public PPInvoiceCNConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceCN");
            this.HasKey(m => new { m.PP_CN_InvoiceId_FK, m.PP_InvoiceId_FK });

            this.HasRequired(c => c.CN_PPInvoice)
                .WithMany(c => c.CN_PPInvoice)
                .HasForeignKey(c => c.PP_CN_InvoiceId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.INV_PPInvoice)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
        }
    }
}
