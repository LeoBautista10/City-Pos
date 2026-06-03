using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationPlanningConfigurations : EntityTypeConfiguration<RequestQuotationPlanning>
    {
        public RequestQuotationPlanningConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Planning");
            this.HasKey<int>(m => m.RequestQuotationId_FK); 

            this.Property(m => m.SamplesTE).IsRequired();
            this.Property(m => m.ProductionTE).IsRequired();
            this.Property(m => m.CalculationOfMaterial).IsRequired();
            this.Property(m => m.Observation).IsRequired().HasMaxLength(250);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
