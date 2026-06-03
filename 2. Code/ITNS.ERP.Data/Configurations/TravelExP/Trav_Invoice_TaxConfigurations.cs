using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Trav_Invoice_TaxConfigurations : EntityTypeConfiguration<Trav_Invoice_Tax>
    {
        public Trav_Invoice_TaxConfigurations()
        {
            this.ToTable("Tb_Trav_Invoice_Tax");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Trav_Invoice)
                .WithMany(a => a.Trav_Invoice_Tax)
                .HasForeignKey(a => a.Trav_InvoiceId_FK);
             
            this.Property(c => c.Tasa).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.IVA).IsOptional();
            this.Property(u => u.Retention).IsOptional();
            this.Property(u => u.TaxCodeSAT).IsOptional();
        }
    }
}