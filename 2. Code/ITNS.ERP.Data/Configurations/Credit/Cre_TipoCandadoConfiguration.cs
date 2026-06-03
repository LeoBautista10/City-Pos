using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    public class Cre_TipoCandadoConfiguration : EntityTypeConfiguration<CreTipoCandado>
    {
        public Cre_TipoCandadoConfiguration()
        {
            this.ToTable("Tb_Cre_TipoCandado");
            this.HasKey(m => m.Id);

            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.QR).IsRequired();
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.SistemaOperativo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
