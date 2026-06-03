using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CXCCXPHistoryConfigurations : EntityTypeConfiguration<CXCCXPHistory>
    {
        public CXCCXPHistoryConfigurations()
        {
            this.ToTable("Tb_CXCCXP_History");
            this.HasKey(m => m.Id);
            this.Property(c => c.Id);

            this.HasRequired(s => s.Currency)
                .WithMany(c => c.CXCCXPHistory)
                .HasForeignKey(c => c.CurrencyId_FK);
             
            this.HasOptional(s => s.CFDI_Invoice)
                .WithMany(c => c.CXCCXPHistory)
                .HasForeignKey(c => c.CFDI_InvoiceId_FK);

            this.HasOptional(s => s.PPInvoice)
                .WithMany(c => c.CXCCXPHistory)
                .HasForeignKey(c => c.PP_InvoceId_FK);

            this.Property(c => c.ToPaid).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6); 

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
