
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class QuotationFileConfigurations : EntityTypeConfiguration<QuotationFile>
    {
        public QuotationFileConfigurations()
        {
            this.ToTable("Tb_Qtn_QuotationFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Quotation)
                .WithMany(a => a.QuotationFile)
                .HasForeignKey(a => a.Qtn_QuotationId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}