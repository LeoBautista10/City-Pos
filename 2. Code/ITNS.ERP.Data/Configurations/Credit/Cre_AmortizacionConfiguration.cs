using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_AmortizacionConfiguration : EntityTypeConfiguration<CreAmortizacion>
    {
        public Cre_AmortizacionConfiguration() {

            this.ToTable("Tb_Cre_Amortizacion");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Credito)
            .WithMany(c => c.Amortizaciones)
            .HasForeignKey(s => s.CreditoId_FK);


            this.Property(c => c.Idx).IsOptional();
            this.Property(c => c.FechaVencimientoOriginal).IsOptional();
            this.Property(c => c.FechaVencim).IsRequired();
            this.Property(c => c.MontoTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Capital).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Intereses).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.FechaPago).IsOptional();

            this.Property(c => c.SaldoPendienteCapital).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.SaldoPendienteIntereses).IsOptional().HasPrecision(18, 6);


            this.Property(c => c.Activo).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
