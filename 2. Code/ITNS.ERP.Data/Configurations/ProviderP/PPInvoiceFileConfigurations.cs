using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceFileConfigurations : EntityTypeConfiguration<PPInvoiceFile>
    {
        public PPInvoiceFileConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.PPInvoice)
                 .WithMany(a => a.PPInvoiceFile)
                 .HasForeignKey(a => a.PP_InvoiceId_FK);
             
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
