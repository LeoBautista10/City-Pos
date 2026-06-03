using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceHistoricalConfigurations : EntityTypeConfiguration<PPInvoiceHistorical>
    {
        public PPInvoiceHistoricalConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceHistorical");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.PPInvoice)
                 .WithMany(a => a.PPInvoiceHistorical)
                 .HasForeignKey(a => a.PP_InvoiceId_FK);

            this.HasRequired(a => a.PPInvoiceStatus)
                 .WithMany(a => a.PPInvoiceHistorical)
                 .HasForeignKey(a => a.PP_InvoiceStatusID_FK);

            this.HasRequired(a => a.User)
                 .WithMany(a => a.PPInvoiceHistorical)
                 .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Comments).IsOptional().HasMaxLength(1000);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
