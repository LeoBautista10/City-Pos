using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CrePreguntasFrecuentesConfiguration : EntityTypeConfiguration<CrePreguntasFrecuentes>
    {
        public CrePreguntasFrecuentesConfiguration()
        {

            this.ToTable("Tb_Cre_PreguntasFrecuentes");

            this.HasKey(m => m.Id);

            this.Property(c => c.Pregunta).IsRequired().HasMaxLength(200);
            this.Property(c => c.Respuesta).IsRequired();
            this.Property(c => c.ImgPath).IsRequired().HasMaxLength(300);
            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
