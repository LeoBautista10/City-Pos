using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoEmpleosConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoEmpleos>
    {
        public Cre_CirculoCreditoEmpleosConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoEmpleos");

            this.HasKey(m => m.Id);
            this.Property(c => c.NombreEmpresa).IsOptional();
            this.Property(c => c.Direccion).IsOptional();
            this.Property(c => c.ColoniaPoblacion).IsOptional();
            this.Property(c => c.DelegacionMunicipio).IsOptional();
            this.Property(c => c.Ciudad).IsOptional();
            this.Property(c => c.Estado).IsOptional();
            this.Property(c => c.CP).IsOptional();
            this.Property(c => c.NumeroTelefono).IsOptional();
            this.Property(c => c.Extension).IsOptional();
            this.Property(c => c.Fax).IsOptional();
            this.Property(c => c.Puesto).IsOptional();
            this.Property(c => c.FechaContratacion).IsOptional();

            this.HasOptional(x => x.CC_UnidadMonetaria)
            .WithMany(x => x.CC_Empleo)
            .HasForeignKey(x => x.Cre_Cat_CC_UnidadMonetaria_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.SalarioMensual).IsOptional();
            this.Property(c => c.FechaUltimoDiaEmpleo).IsOptional();
            this.Property(c => c.FechaVerificacionEmpleo).IsOptional();

            this.HasOptional(x => x.CirculoCredito)
            .WithMany(x => x.CC_Empleos)
            .HasForeignKey(x => x.Cre_CirculoCredito_FK)
            .WillCascadeOnDelete(true);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
