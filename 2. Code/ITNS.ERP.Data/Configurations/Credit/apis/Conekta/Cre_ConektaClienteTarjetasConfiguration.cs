using ITNS.ERP.Model.Credit.apis.Conekta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.Conekta
{
    public class Cre_ConektaClienteTarjetasConfiguration : EntityTypeConfiguration<Cre_ConektaClienteTarjetas>
    {
        public Cre_ConektaClienteTarjetasConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaClienteTarjetas");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.ConektaCliente)
             .WithMany(c => c.CreConektaClienteTarjetas)
             .HasForeignKey(s => s.ConektaClienteId_FK);


            this.Property(c => c.PaymentSourceId).IsRequired().HasMaxLength(100); ;
            this.Property(c => c.Ultimos4).IsRequired().HasMaxLength(20); ;
            this.Property(c => c.Bin).IsRequired().HasMaxLength(20); ;
            this.Property(c => c.TipoTarjeta).IsRequired();
            this.Property(c => c.MesExpiracion).IsRequired();
            this.Property(c => c.AnioExpiracion).IsRequired();
            this.Property(c => c.MarcaTarjeta).IsRequired().HasMaxLength(100); ;
            this.Property(c => c.Domiciliada).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
