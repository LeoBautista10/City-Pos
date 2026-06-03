using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceItemTaxesConfigurations : EntityTypeConfiguration<CFDI_InvoiceItemTaxes>
    {
        public CFDI_InvoiceItemTaxesConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceItemTaxes");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Id).IsUnique();

            this.HasRequired(s => s.CFDI_InvoiceItem)
                .WithMany(c => c.CFDI_InvoiceItemTaxes)
                .HasForeignKey(s => s.CFDI_InvoiceItemId_FK);

            this.HasRequired(s => s.ValueTaxes)
                .WithMany(c => c.CFDI_InvoiceItemTaxes)
                .HasForeignKey(s => s.ValueTaxesId_FK); 

            this.Property(c => c.Value).IsRequired().HasPrecision(18, 6); 
            this.Property(c => c.Percentage).IsRequired();
            this.Property(c => c.IvaValue).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Iva).IsRequired();
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.IvaTotal).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}