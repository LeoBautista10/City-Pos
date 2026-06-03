using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationProductionConfigurations : EntityTypeConfiguration<RequestQuotationProduction>
    {
        public RequestQuotationProductionConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Production");
            this.HasKey<int>(m => m.RQ_RequestQuotationId_FK); 

            this.Property(m => m.ProcessingCapacity).IsRequired();
            this.Property(m => m.InstallationCapacity).IsRequired();
            this.Property(m => m.EstimatedAmountForMonthlyDelivery).IsRequired();
            this.Property(m => m.PartsHours).IsRequired();
            this.Property(m => m.Time).IsRequired();
            this.Property(m => m.Observation).IsOptional().HasMaxLength(250);
            this.Property(m => m.TypeMachinery).IsRequired();
            this.Property(m => m.TypeTooling).IsRequired();
            this.Property(m => m.Presentation).IsRequired();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
