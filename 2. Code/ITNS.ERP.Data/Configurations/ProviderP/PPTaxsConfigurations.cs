
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPTaxsConfigurations : EntityTypeConfiguration<PPTaxs>
    {
        public PPTaxsConfigurations()
        {
            this.ToTable("Tb_PP_Taxs");
            this.HasKey(m => m.Id);
              
            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPTaxs)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(c => c.Tasa).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.IVA).IsOptional();
            this.Property(u => u.Retention).IsOptional();
            this.Property(u => u.TaxCodeSAT).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
