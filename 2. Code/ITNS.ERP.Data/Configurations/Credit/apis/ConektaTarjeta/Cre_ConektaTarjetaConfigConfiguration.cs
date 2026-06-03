using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.ConektaTarjeta
{
    class Cre_ConektaTarjetaConfigConfiguration : EntityTypeConfiguration<Cre_ConektaTarjetaConfig>
    {
        public Cre_ConektaTarjetaConfigConfiguration()
        {

            this.ToTable("Tb_Cre_ConektaTarjetaConfig");

            this.HasKey(m => m.Id);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(50);
            this.Property(c => c.Valor).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
