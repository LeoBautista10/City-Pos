using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_CandadoActivoConfiguration : EntityTypeConfiguration<CreCandadoActivo>
    {
        public Cre_CandadoActivoConfiguration()
        {
            this.ToTable("Tb_Cre_CandadoActivo");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CreTipoCandado)
            .WithMany(c => c.CreCandadoActivo)
            .HasForeignKey(s => s.CreTipoCandadoId_Fk);

            
            this.Property(c => c.SistemaOperativo).IsRequired().HasMaxLength(100);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
