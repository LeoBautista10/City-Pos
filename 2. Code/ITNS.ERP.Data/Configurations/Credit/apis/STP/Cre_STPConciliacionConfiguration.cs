using ITNS.ERP.Model.Credit.apis.STP;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.STP
{
    public class Cre_STPConciliacionConfiguration : EntityTypeConfiguration<Cre_STPConciliacion>
    {
        public Cre_STPConciliacionConfiguration()
        {
            this.ToTable("Tb_Cre_STPConciliacion");

            this.HasKey(m => m.Id);

            this.Property(c => c.ClaveRastreo).IsRequired().HasMaxLength(100);
            this.Property(c => c.FechaOperacion).IsRequired();
            this.Property(c => c.MontoRecibidoTransaccion).IsOptional().HasPrecision(18,2);
            this.Property(c => c.MontoRecibidoConciliacionSTP).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.EstatusConciliacion).IsRequired();

            this.HasOptional(s => s.CreCredito)
            .WithMany(x => x.CreSTPConciliacion)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
