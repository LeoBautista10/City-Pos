using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    class RequestQuotation_ProcessConfigurations : EntityTypeConfiguration<RequestQuotationProcess>
    {
        public RequestQuotation_ProcessConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Process");
            this.HasKey(m => m.RequestQuotationId_FK);

            this.Property(m => m.ProcessType).IsRequired();
            this.Property(m => m.ToolingType).IsRequired();
            this.Property(m => m.Tolerance).IsRequired();
            this.Property(m => m.CompleteDraw).IsRequired();
            this.Property(m => m.RecivedSample).IsRequired();
            this.Property(m => m.MeasurementEquip).IsRequired();
            this.Property(m => m.Cavities).IsRequired();
            this.Property(m => m.PiecesPerPresentation).IsRequired().HasPrecision(18, 6);

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
