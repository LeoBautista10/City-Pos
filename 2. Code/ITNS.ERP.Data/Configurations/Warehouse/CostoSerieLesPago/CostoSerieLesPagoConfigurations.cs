using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CostoSerieLesPagoConfigurations : EntityTypeConfiguration<CostoSerieLesPago>
    {
        public CostoSerieLesPagoConfigurations()
        {
            this.ToTable("Tb_CostoSerieLesPago");
            this.HasKey(m => m.Id);
            this.Property(u => u.Serie).IsOptional().HasMaxLength(300);
            this.Property(u => u.Costo).IsRequired().HasPrecision(18, 6);

           
        }
    }
}
