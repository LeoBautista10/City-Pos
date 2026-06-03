using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceInvoicesRelatedConfigurations : EntityTypeConfiguration<CFDI_InvoiceInvoicesRelated>
    {
        public CFDI_InvoiceInvoicesRelatedConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceInvoicesRelated");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new { m.InvoiceId_OR_FK, m.InvoiceId_AP_FK }).IsUnique();
             
            this.HasRequired(s => s.Invoice_OR)
                .WithMany(c => c.InvoiceInvoicesRelatedOR)
                .HasForeignKey(s => s.InvoiceId_OR_FK);

            this.HasRequired(s => s.Invoice_AP)
                .WithMany(c => c.InvoiceInvoicesRelatedAP)
                .HasForeignKey(c => c.InvoiceId_AP_FK);

            this.HasRequired(s => s.SAT_TypeRelation)
               .WithMany(c => c.CFDI_InvoiceInvoicesRelated)
               .HasForeignKey(c => c.Sys_SAT_TypeRelationId_FK);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}