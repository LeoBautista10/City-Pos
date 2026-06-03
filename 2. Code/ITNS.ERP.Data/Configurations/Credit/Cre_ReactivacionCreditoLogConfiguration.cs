using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ReactivacionCreditoLogConfiguration : EntityTypeConfiguration<CreReactivacionCreditoLog>
    {
        public Cre_ReactivacionCreditoLogConfiguration()
        {
            this.ToTable("Tb_Cre_ReactivacionCreditoLog");

            this.HasKey(m => m.Id);

            this.HasOptional(x => x.Cre_Credito)
                .WithMany(x => x.CreReactivacionCreditoLog)
                .HasForeignKey(x => x.Cre_CreditoId_FK);

            this.Property(c => c.FechaSiguente).IsRequired();
            this.Property(c => c.FechaUltimoPago).IsOptional();
            this.Property(c => c.MontoTotalCapital).IsRequired();
            this.Property(c => c.MontoTotalInteres).IsRequired();
            this.Property(c => c.MontoTotalPagado).IsRequired();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
