using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_EvaluacionConfiguration : EntityTypeConfiguration<CreEvaluacion>
    {
        public Cre_EvaluacionConfiguration() {

            this.ToTable("Tb_Cre_Evaluacion");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Dispositivo)
.WithMany(c => c.EvaluacionCredito)
.HasForeignKey(s => s.DispositivoId_FK);


            this.Property(c => c.Pregunta).IsRequired().HasMaxLength(500);
            this.Property(c => c.Reduccion).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Evaluacion).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
