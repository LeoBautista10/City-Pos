
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceAdvConfiguration : EntityTypeConfiguration<PPInvoiceAdv>
    {
        public PPInvoiceAdvConfiguration()
        {
            this.ToTable("Tb_PP_InvoiceAdv");
            this.HasKey(m => new { m.PP_Invoice_ADV_Id_FK, m.PP_Invoice_THI_Id_FK });

            this.HasRequired(c => c.PPInvoiceAdvance)
                .WithMany(c => c.PPInvoiceAdv_ADV)
                .HasForeignKey(c => c.PP_Invoice_ADV_Id_FK);

            this.HasRequired(c => c.PPInvoiceThird)
                .WithMany(c => c.PPInvoiceAdv_THI)
                .HasForeignKey(c => c.PP_Invoice_THI_Id_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
