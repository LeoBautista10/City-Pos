using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConketaEfectivo
{
    public class Cre_ConektaEfectivoReferenciasConfiguration : EntityTypeConfiguration<Cre_ConektaEfectivoReferencias>
    {
        public Cre_ConektaEfectivoReferenciasConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaEfectivoReferencias");

            this.HasKey(m => m.Id);


            this.HasRequired(s => s.Credito)
             .WithMany(c => c.CreConektaEfectivoReferencias)
             .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.Referencia).IsRequired().HasMaxLength(100);
            this.Property(c => c.FechaVencim).IsRequired();
            this.Property(c => c.CustomerId).IsRequired();
            this.Property(c => c.Activa).IsRequired();
            this.Property(c => c.BBVAConvenio).IsOptional().HasMaxLength(20);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
