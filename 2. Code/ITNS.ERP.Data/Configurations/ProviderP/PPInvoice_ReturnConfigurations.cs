using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoice_ReturnConfigurations : EntityTypeConfiguration<PPInvoice_Return>
    {
        public PPInvoice_ReturnConfigurations()
        {
            this.ToTable("Tb_PP_Invoice_Return");
            this.HasKey<int>(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(c => c.Company)
                .WithMany(c => c.PPInvoice_Return)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPInvoice_Return)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Status).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
