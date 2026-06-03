using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationFilesConfigurations : EntityTypeConfiguration<RequestQuotationFiles>
    {
        public RequestQuotationFilesConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_File");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.RequestQuotation)
           .WithMany(c => c.RQ_File)
           .HasForeignKey(c => c.RequestQuotationID_FK);

            this.Property(m => m.Department).IsRequired();
            this.Property(m => m.Name).IsRequired().HasMaxLength(300);
            this.Property(m => m.Route).IsRequired().HasMaxLength(120);
            this.Property(m => m.RequestQuotationID_FK).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

