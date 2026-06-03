using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConketaEfectivo
{
    public class Cre_ConektaEfectivoOrdenDePagoConfiguration : EntityTypeConfiguration<Cre_ConektaEfectivoOrdenDePago>
    {
        public Cre_ConektaEfectivoOrdenDePagoConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaEfectivoOrdenDePago");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.CreConektaEfectivoOrdenesDePago)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.FechaVencim).IsRequired();
            this.Property(c => c.Monto).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.NumeroOrden).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia).IsOptional().HasMaxLength(100);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
