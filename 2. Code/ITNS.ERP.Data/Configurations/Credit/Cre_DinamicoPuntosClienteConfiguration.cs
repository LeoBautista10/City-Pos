using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_DinamicoPuntosClienteConfiguration : EntityTypeConfiguration<Cre_DinamicoPuntosCliente>
    {
        public Cre_DinamicoPuntosClienteConfiguration()
        {

            this.ToTable("Tb_Cre_DinamicoPuntosCliente");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_PonderacionCliente)
            .WithMany(x => x.CreDinamicoPuntosCliente)
            .HasForeignKey(x => x.Cre_PonderacionCliente_FK);

            this.Property(c => c.TipoValor).IsRequired();
            this.Property(c => c.Valor).IsOptional();
            this.Property(c => c.Puntos).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
