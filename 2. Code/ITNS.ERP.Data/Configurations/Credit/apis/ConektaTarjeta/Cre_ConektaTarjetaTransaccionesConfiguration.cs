using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConektaTarjeta
{
    public class Cre_ConektaTarjetaTransaccionesConfiguration : EntityTypeConfiguration<Cre_ConektaTarjetaTransacciones>
    {
        public Cre_ConektaTarjetaTransaccionesConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaTarjetaTransacciones");

            this.HasKey(m => m.Id);
            this.HasOptional(s => s.Credito)
             .WithMany(c => c.CreConektaTarjetaTransacciones)
             .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.Tipo).IsRequired();
            this.Property(c => c.Fecha).IsRequired();
            this.Property(c => c.Referencia1).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia2).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia3).IsOptional().HasMaxLength(100);
            this.Property(c => c.Referencia4).IsOptional().HasMaxLength(100);
            this.Property(c => c.Monto).IsOptional().HasPrecision(18, 6);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
