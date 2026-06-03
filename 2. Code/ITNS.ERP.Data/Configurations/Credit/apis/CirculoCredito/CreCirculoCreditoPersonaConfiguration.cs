using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class CreCirculoCreditoPersonaConfiguration : EntityTypeConfiguration<CreCirculoCreditoPersona>
    {
        public CreCirculoCreditoPersonaConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoPersona");

            this.HasKey(m => m.Id);


            this.Property(c => c.ApellidoPaterno).IsOptional().HasMaxLength(100);
            this.Property(c => c.ApellidoMaterno).IsOptional().HasMaxLength(100);
            this.Property(c => c.Nombres).IsOptional().HasMaxLength(100);
            this.Property(c => c.FechaNacimiento).IsOptional();
            this.Property(c => c.RFC).IsOptional().HasMaxLength(15);
            this.Property(c => c.Nacionalidad).IsOptional().HasMaxLength(5);

            this.HasOptional(x => x.CC_Residencia)
            .WithMany(x => x.CC_Persona)
            .HasForeignKey(x => x.Cre_Cat_CC_ResidenciaId_FK)
            .WillCascadeOnDelete();

            this.HasOptional(x => x.CC_EstadoCivil)
            .WithMany(x => x.CC_Persona)
            .HasForeignKey(x => x.Cre_Cat_CC_EstadoCivil_FK)
            .WillCascadeOnDelete();

            this.Property(c => c.Sexo).IsOptional();
            this.Property(c => c.NumeroDependientes).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
