using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    class Cre_CirculoCreditoCANConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoCAN>
    {
        public Cre_CirculoCreditoCANConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoCAN");

            this.HasKey(m => m.Id);
            this.Property(c => c.IdentificadorCAN).IsOptional();
            this.Property(c => c.PrelacionOrigen).IsOptional();
            this.Property(c => c.PrelacionActual).IsOptional();
            this.Property(c => c.FechaAperturaCAN).IsOptional();
            this.Property(c => c.FechaCancelacionCAN).IsOptional();
            this.Property(c => c.HistoricoCAN).IsOptional();
            this.Property(c => c.FechaMACAN).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
