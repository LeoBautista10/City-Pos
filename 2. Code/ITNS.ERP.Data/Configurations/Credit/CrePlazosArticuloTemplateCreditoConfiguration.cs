using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CrePlazosArticuloTemplateCreditoConfiguration : EntityTypeConfiguration<CrePlazosArticuloTemplateCredito>
    {
        public CrePlazosArticuloTemplateCreditoConfiguration()
        {
            this.ToTable("Tb_Cre_PlazosArticuloTemplateCredito");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.ArticuloTemplateCredito)
            .WithMany(c => c.Plazos)
            .HasForeignKey(s => s.ArticuloTemplateCreditoId_FK);

            this.Property(c => c.Semanas).IsRequired();
            this.Property(c => c.Enganche).IsRequired();
            this.Property(c => c.Interes).IsRequired();

            this.Property(c => c.ArticuloId_FK).IsOptional();
            this.Property(c => c.TemplateCreditoId_FK).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
