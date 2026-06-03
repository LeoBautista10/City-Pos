
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceCPConfigurations : EntityTypeConfiguration<PPInvoiceCP>
    {
        public PPInvoiceCPConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceCP");
            this.HasKey(m => new { m.PP_CP_InvoiceId_FK, m.PP_InvoiceId_FK });

            this.HasRequired(c => c.CP_PPInvoice)
                .WithMany(c => c.CP_PPInvoice)
                .HasForeignKey(c => c.PP_CP_InvoiceId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.CPINV_PPInvoice)
                .HasForeignKey(c => c.PP_InvoiceId_FK); 
        }
    }
}
