using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_PlazosTemplateCreditoConfiguration : EntityTypeConfiguration<CrePlazosTemplateCredito>
    {

        public Cre_PlazosTemplateCreditoConfiguration()
        {

            this.ToTable("Tb_Cre_PlazosTemplateCredito");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.TemplateCredito)
            .WithMany(c => c.PlazosTemplate)
            .HasForeignKey(s => s.TemplateCreditoId_FK);


            this.Property(c => c.Semanas).IsRequired();
            this.Property(c => c.Enganche).IsOptional();
            this.Property(c => c.Interes).IsOptional();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }

    }
}
