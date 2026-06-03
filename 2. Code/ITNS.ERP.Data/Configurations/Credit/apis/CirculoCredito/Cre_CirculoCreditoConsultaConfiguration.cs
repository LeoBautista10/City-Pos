using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoConsultaConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoConsulta>
    {
        public Cre_CirculoCreditoConsultaConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoConsulta");

            this.HasKey(m => m.Id);
            this.Property(c => c.FechaConsulta).IsOptional();
            this.Property(c => c.NombreOtorgante).IsOptional();
            this.Property(c => c.TelefonoOtorgante).IsOptional();
            this.Property(c => c.TipoCredito).IsOptional();
            this.Property(c => c.ImporteCredito).IsOptional();


            this.HasOptional(x => x.CC_UnidadMonetaria)
            .WithMany(x => x.CC_Consulta)
            .HasForeignKey(x => x.Cre_Cat_CC_UnidadMonetaria_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CC_TipoResponsabilidad)
            .WithMany(x => x.CC_Consulta)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoResponsabilidad_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CirculoCredito)
            .WithMany(x => x.CC_Consultas)
            .HasForeignKey(x => x.Cre_CirculoCredito_FK)
            .WillCascadeOnDelete(true);



            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
