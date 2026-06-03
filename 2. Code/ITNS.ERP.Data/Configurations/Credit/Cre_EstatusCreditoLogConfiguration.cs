using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_EstatusCreditoLogConfiguration : EntityTypeConfiguration<CreEstatusCreditoLog>
    {
        public Cre_EstatusCreditoLogConfiguration()
        {
            this.ToTable("Tb_Cre_EstatusCreditoLog");

            this.HasKey(m => m.Id);

            this.HasOptional(x => x.Cre_Credito)
                .WithMany(x => x.CreEstatusCreditoLogs)
                .HasForeignKey(x => x.Cre_CreditoId_FK);

            this.Property(c => c.FechaVencim).IsOptional();
            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.EstatusCredito).IsRequired();



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
