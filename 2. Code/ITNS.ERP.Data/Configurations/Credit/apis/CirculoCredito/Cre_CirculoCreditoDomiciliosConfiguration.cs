using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoDomiciliosConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoDomicilios>
    {
        public Cre_CirculoCreditoDomiciliosConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoDomicilios");

            this.HasKey(m => m.Id);
            this.Property(c => c.Direccion).IsOptional();
            this.Property(c => c.ColoniaPoblacion).IsOptional();
            this.Property(c => c.DelegacionMunicipio).IsOptional();
            this.Property(c => c.Ciudad).IsOptional();
            this.Property(c => c.Estado).IsOptional();
            this.Property(c => c.CP).IsOptional();
            this.Property(c => c.FechaResidencia).IsOptional();
            this.Property(c => c.FechaRegistroDomicilio).IsOptional(); 
            this.Property(c => c.NumeroTelefono).IsOptional();


            this.HasOptional(x => x.CC_TipoDomicilio)
            .WithMany(x => x.CC_Domicilios)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoDomicilio_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CC_TipoAsentamiento)
            .WithMany(x => x.CC_Domicilios)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoAsentamiento_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CirculoCredito)
            .WithMany(x => x.CC_Domicilios)
            .HasForeignKey(x => x.Cre_CirculoCredito_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
