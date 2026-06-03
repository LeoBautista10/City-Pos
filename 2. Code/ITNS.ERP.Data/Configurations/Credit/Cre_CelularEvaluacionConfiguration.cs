using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CelularEvaluacionConfiguration : EntityTypeConfiguration<CreCelularEvaluacion>
    {
        public Cre_CelularEvaluacionConfiguration() {

            this.ToTable("Tb_Cre_CelularEvaluacion");

            this.HasKey(m => m.Id);

            this.Property(c => c.Nombre).IsRequired().HasMaxLength(500);
            this.Property(c => c.Reduccion).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Activo).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
