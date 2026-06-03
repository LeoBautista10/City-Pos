using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceRelationConfiguration : EntityTypeConfiguration<CFDI_InvoiceRelation>
    {
        public CFDI_InvoiceRelationConfiguration()
        {
            this.ToTable("Tb_CFDI_InvoiceRelation");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Id).IsUnique();

            this.HasRequired(s => s.Invoice_NC)
                .WithMany(c => c.InvoiceRelationNC)
                .HasForeignKey(s => s.InvoiceId_NC);

            this.HasOptional(s => s.Invoice_OR)
                .WithMany(c => c.InvoiceRelationOR)
                .HasForeignKey(s => s.InvoiceId_OR);

            this.HasOptional(s => s.Invoice_AP)
                .WithMany(c => c.InvoiceRelationAP)
                .HasForeignKey(c => c.InvoiceId_AP);
              
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);  

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}