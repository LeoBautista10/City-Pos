using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationStandardDaysConfigurations : EntityTypeConfiguration<RequestQuotationStandardDays>
    {
        public RequestQuotationStandardDaysConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotationStandardDays");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(m => m.Department).IsRequired().HasMaxLength(120);
            this.Property(m => m.Days).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

