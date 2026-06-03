using ITNS.ERP.Model.Credit.apis.STP;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.STP
{
    class Cre_STPSolicitudesConfiguration : EntityTypeConfiguration<Cre_STPSolicitudes>
    {
        public Cre_STPSolicitudesConfiguration()
        {
            this.ToTable("Tb_Cre_STPSolicitudes");

            this.HasKey(m => m.Id);


            this.Property(c => c.ClaveRastreo).IsRequired();
            this.Property(c => c.FechaOperacion).IsRequired();
            this.Property(c => c.Pagada).IsRequired();
            this.Property(c => c.Monto).IsOptional();
            this.Property(c => c.ClabeSTP).IsOptional();
            this.Property(c => c.IdSTP).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
