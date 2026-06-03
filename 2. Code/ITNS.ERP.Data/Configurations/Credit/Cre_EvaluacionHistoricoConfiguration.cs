using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_EvaluacionHistoricoConfiguration : EntityTypeConfiguration<CreEvaluacionHistorico>
    {
        public Cre_EvaluacionHistoricoConfiguration() {

            this.ToTable("Tb_Cre_EvaluacionHistorico");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.EvaluacionHistorico)
            .HasForeignKey(s => s.ClienteId_FK);

            this.HasOptional(s => s.Sucursal)
            .WithMany(c => c.EvaluacionHistoricos)
            .HasForeignKey(s => s.WarehouseId_FK);

            this.HasOptional(s => s.Credito)
            .WithMany(c => c.CreEvaluacionHistorico)
            .HasForeignKey(s => s.CreditoId_FK);

            this.Property(c => c.BuroInternoCelulares).IsRequired();
            this.Property(c => c.BuroInternoPersonas).IsRequired();
            this.Property(c => c.CalificacionBuro).IsRequired();
            this.Property(c => c.MontoAutorizado).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

            this.Property(c => c.DirCalle).IsOptional().HasMaxLength(100);
            this.Property(c => c.DirCiudad).IsOptional().HasMaxLength(100);
            this.Property(c => c.DirCol).IsOptional().HasMaxLength(100);
            this.Property(c => c.DirEstado).IsOptional().HasMaxLength(100);

            this.Property(c => c.NumeroExterior).IsOptional().HasMaxLength(25);
            this.Property(c => c.NumeroInterior).IsOptional().HasMaxLength(25);
            this.Property(c => c.CalleReferencia).IsOptional().HasMaxLength(100);
            this.Property(c => c.CodigoPostal).IsOptional().HasMaxLength(5);

            this.Property(c => c.EvalBuro).IsOptional();
            this.Property(c => c.EvalCirculoCredito).IsOptional();

            this.Property(c => c.ResultadoAprobacion).IsOptional();
            this.Property(c => c.RangoAsignado).IsOptional();

            this.Property(c => c.DescripcionProducto).IsOptional();
            this.Property(c => c.RangoAsignadoValorMinimo).IsOptional();
            this.Property(c => c.RangoAsignadoValorMaximo).IsOptional();

            this.Property(c => c.TipoScoring).IsOptional();
            this.Property(c => c.ModeliasId).IsOptional();


        }
    }
}
