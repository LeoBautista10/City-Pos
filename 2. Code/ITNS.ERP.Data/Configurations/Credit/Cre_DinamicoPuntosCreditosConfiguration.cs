using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_DinamicoPuntosCreditosConfiguration : EntityTypeConfiguration<Cre_DinamicoPuntosCreditos>
    {
        public Cre_DinamicoPuntosCreditosConfiguration()
        {

            this.ToTable("Tb_Cre_DinamicoPuntosCreditos");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Dinamico)
            .WithMany(x => x.CreDinamicoPuntosCreditos)
            .HasForeignKey(x => x.Cre_Dinamico_FK);

            this.Property(c => c.CalificacionCredito).IsRequired();
            this.Property(c => c.Puntos).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
