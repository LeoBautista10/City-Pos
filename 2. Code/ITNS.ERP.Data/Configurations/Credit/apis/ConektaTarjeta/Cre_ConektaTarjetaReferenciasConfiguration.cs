using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConektaTarjeta
{
    public class Cre_ConektaTarjetaReferenciasConfiguration : EntityTypeConfiguration<Cre_ConektaTarjetaReferencias>
    {
        public Cre_ConektaTarjetaReferenciasConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaTarjetaReferencias");

            this.HasKey(m => m.Id);


            this.HasRequired(s => s.Credito)
             .WithMany(c => c.CreConektaTarjetaReferencias)
             .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.Referencia).IsRequired().HasMaxLength(100);
            this.Property(c => c.FechaVencim).IsRequired();
            this.Property(c => c.CustomerId).IsRequired();
            this.Property(c => c.Activa).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
