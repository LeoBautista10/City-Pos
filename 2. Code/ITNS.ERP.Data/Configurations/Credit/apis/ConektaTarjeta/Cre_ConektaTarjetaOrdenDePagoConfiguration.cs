using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConektaTarjeta
{
    public class Cre_ConektaTarjetaOrdenDePagoConfiguration : EntityTypeConfiguration<Cre_ConektaTarjetaOrdenDePago>
    {
        public Cre_ConektaTarjetaOrdenDePagoConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaTarjetaOrdenDePago");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.CreConektaTarjetaOrdenDePago)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.NumeroOrden).IsRequired().HasMaxLength(100);
            this.Property(c => c.CheckoutId).IsOptional().HasMaxLength(200);
            this.Property(c => c.Monto).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Estatus).IsRequired();
            this.Property(c => c.FechaVencim).IsOptional();
            this.Property(c => c.FechaAplicacion).IsOptional();

            this.Property(c => c.NombreTarjeta).IsOptional().HasMaxLength(200);
            this.Property(c => c.MesExpiracionTarjeta).IsOptional();
            this.Property(c => c.AnioExpiracionTarjeta).IsOptional();
            this.Property(c => c.UltimosDigitosTarjeta).IsOptional();
            this.Property(c => c.TokenId).IsOptional().HasMaxLength(100);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
