using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloTemplateCreditoConfiguration : EntityTypeConfiguration<CreArticuloTemplateCredito>
    {
        public Cre_ArticuloTemplateCreditoConfiguration() {

            this.ToTable("Tb_Cre_ArticuloTemplateCredito");

            this.HasKey(m => m.Id);

            this.Property(c => c.TemplateCreditoId_FK).IsRequired();
            this.Property(c => c.ArticuloId_FK).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
