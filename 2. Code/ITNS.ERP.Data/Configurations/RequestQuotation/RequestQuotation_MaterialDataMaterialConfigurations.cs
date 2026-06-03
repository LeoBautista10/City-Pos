using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotation_MaterialDataMaterialConfigurations : EntityTypeConfiguration<RequestQuotationMaterialDataMaterial>
    {
        public RequestQuotation_MaterialDataMaterialConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_MaterialData_Material");
            this.HasKey(m => m.Id);

            this.HasRequired(c => c.RequestQuotation)
                .WithMany(c => c.RQ_MaterialDataMaterial)
                .HasForeignKey(c => c.RequestQuotationId_FK);

            this.Property(m => m.Material).IsRequired().HasMaxLength(120);
            
            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
