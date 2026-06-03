using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ValueTaxesConfigurations: EntityTypeConfiguration<ValueTaxes>
    {
        public ValueTaxesConfigurations()
        {
            this.ToTable("Tb_Cat_ValueTaxes");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Taxes)
                 .WithMany(a => a.ValueTaxes)
                 .HasForeignKey(a => a.TaxesId_FK);

            this.HasRequired(a => a.TaxClass)
                .WithMany(a => a.ValueTaxes)
                .HasForeignKey(a => a.TaxClassId_FK);  

            this.Property(u => u.Value).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Percentage).IsRequired();
            this.Property(c => c.IvaValue).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Iva).IsRequired();
            this.Property(c => c.Label).IsOptional().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
