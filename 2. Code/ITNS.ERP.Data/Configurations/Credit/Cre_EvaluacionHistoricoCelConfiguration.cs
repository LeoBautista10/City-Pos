using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_EvaluacionHistoricoCelConfiguration : EntityTypeConfiguration<CreEvaluacionHistoricoCelGarantia>
    {
        public Cre_EvaluacionHistoricoCelConfiguration() {

            this.ToTable("Tb_Cre_EvaluacionHistoricoCelular");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.EvaluacionHistorico)
            .WithMany(c => c.EvaluacionHistoricoCelular)
            .HasForeignKey(s => s.EvaluacionHistoricoId_FK);


            this.Property(c => c.DescripcionParametro).IsRequired();
            this.Property(c => c.Calificacion).IsRequired();
            this.Property(c => c.Reduccion).IsRequired().HasPrecision(18, 6);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
