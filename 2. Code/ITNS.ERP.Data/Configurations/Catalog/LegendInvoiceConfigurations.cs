using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class LegendInvoiceConfigurations : EntityTypeConfiguration<LegendInvoice>
    {

        public LegendInvoiceConfigurations()
        {
            this.ToTable("Tb_Cat_LegendInvoice");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.LegendInvoice)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.Description).IsRequired();
            this.Property(u => u.TaxProvision).IsOptional();
            this.Property(u => u.Rule).IsOptional();
            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
         
    }
}
