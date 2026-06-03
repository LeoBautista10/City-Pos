using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoCreditosConfiguration : EntityTypeConfiguration<Cre_CirculoCreditoCreditos>
    {
        public Cre_CirculoCreditoCreditosConfiguration()
        {

            this.ToTable("Tb_Cre_CirculoCreditoCreditos");

            this.HasKey(m => m.Id);


            this.Property(c => c.FechaActualizacion).IsOptional();
            this.Property(c => c.RegistroImpugnado).IsOptional();
            this.Property(c => c.NombreOtorgante).IsOptional();
            this.Property(c => c.CuentaActual).IsOptional();


            this.HasOptional(x => x.CC_TipoResponsabilidad)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoResponsabilidad_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CC_TipoCuenta)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoCuenta_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CC_TipoCredito)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_TipoCredito_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.ValorActivoValuacion).IsOptional();
            this.Property(c => c.NumeroPagos).IsOptional();

            this.HasOptional(x => x.CC_FrecuenciaPagos)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_FrecuenciaPagos_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.MontoPagar).IsOptional();
            this.Property(c => c.FechaAperturaCuenta).IsOptional();
            this.Property(c => c.FechaUltimoPago).IsOptional();
            this.Property(c => c.FechaUltimaCompra).IsOptional();
            this.Property(c => c.FechaReporte).IsOptional();
            this.Property(c => c.CreditoMaximo).IsOptional();
            this.Property(c => c.SaldoActual).IsOptional();
            this.Property(c => c.LimiteCredito).IsOptional();
            this.Property(c => c.SaldoVencido).IsOptional();
            this.Property(c => c.NumeroPagosVencidos).IsOptional();
            this.Property(c => c.PagoActual).IsOptional();
            this.Property(c => c.HistoricoPagos).IsOptional();
            this.Property(c => c.TotalPagosReportados).IsOptional();
            this.Property(c => c.PeorAtraso).IsOptional();
            this.Property(c => c.FechaPeorAtraso).IsOptional();
            this.Property(c => c.SaldoVencidoPeorAtraso).IsOptional();

            this.HasOptional(x => x.CC_CAN)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_Can_FK)
            .WillCascadeOnDelete(true);


            this.HasOptional(x => x.CC_Prevencion)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_Cat_CC_Prevencion_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.FechaCierreCuenta).IsOptional();

            this.HasOptional(x => x.CirculoCredito)
            .WithMany(x => x.CC_Creditos)
            .HasForeignKey(x => x.Cre_CirculoCredito_FK)
            .WillCascadeOnDelete(true);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }

    }
}
