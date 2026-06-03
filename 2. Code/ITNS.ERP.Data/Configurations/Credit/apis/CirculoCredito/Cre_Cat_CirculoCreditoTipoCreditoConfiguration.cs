using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoTipoCreditoConfiguration : EntityTypeConfiguration<Cre_Cat_CirculoCredito_TipoCredito>
    {
        public Cre_Cat_CirculoCreditoTipoCreditoConfiguration()
        {

            this.ToTable("Tb_Cre_Cat_CirculoCreditoTipoCredito");

            this.HasKey(x => x.Id);


            this.Property(c => c.Clave).IsRequired().HasMaxLength(50);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(200);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
