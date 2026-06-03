using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoUnidadMonetariaConfiguration : EntityTypeConfiguration<Cre_Cat_CirculoCreditoUnidadMonetaria>
    {
        public Cre_Cat_CirculoCreditoUnidadMonetariaConfiguration()
        {

            this.ToTable("Tb_Cre_Cat_CirculoCreditoUnidadMonetaria");

            this.HasKey(x => x.Id);


            this.Property(c => c.Valor).IsRequired().HasMaxLength(50);
            this.Property(c => c.Moneda).IsRequired().HasMaxLength(200);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
