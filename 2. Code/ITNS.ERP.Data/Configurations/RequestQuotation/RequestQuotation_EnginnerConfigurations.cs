using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotation_EnginnerConfigurations : EntityTypeConfiguration<RequestQuotationEngineer>
    {
        public RequestQuotation_EnginnerConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Engineer");
            this.HasKey<int>(m => m.RQ_RequestQuotationId_FK);

            this.Property(m => m.TypeMaterial).IsRequired();
            this.Property(m => m.TechnicalSpecification).IsRequired();
            this.Property(m => m.Cost).IsRequired().HasPrecision(18, 6);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
