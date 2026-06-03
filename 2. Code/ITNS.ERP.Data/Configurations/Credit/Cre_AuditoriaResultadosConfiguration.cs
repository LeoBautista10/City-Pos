using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_AuditoriaResultadosConfiguration : EntityTypeConfiguration<CreAuditoriaResultados>
    {
        public Cre_AuditoriaResultadosConfiguration()
        {
            this.ToTable("Tb_Cre_AuditoriaResultados");

            this.HasKey(m => m.Id);

            this.Property(c => c.FechaEjecucion).IsRequired();
            this.Property(c => c.NombreScript).IsRequired().HasMaxLength(500);
            this.Property(c => c.Resultado).IsRequired();
            this.Property(c => c.Descripcion).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
