using ITNS.ERP.Model.Credit.apis.STP;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.STP
{
    public class Cre_STPHistoricoConsultaConciliacionConfiguration : EntityTypeConfiguration<Cre_STPHistoricoConsultaConciliacion>
    {
        public Cre_STPHistoricoConsultaConciliacionConfiguration()
        {
            this.ToTable("Tb_Cre_STPHistoricoConsultaConciliacion");
            this.HasKey(m => m.Id);


            this.Property(c => c.Info).IsRequired();
            this.Property(c => c.FechaConsulta).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
