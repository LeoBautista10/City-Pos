using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_PagoAmortizacionConfiguration : EntityTypeConfiguration<CrePagoAmortizacion>
    {
        public Cre_PagoAmortizacionConfiguration() {

            this.ToTable("Tb_Cre_PagoAmortizacion");

            this.HasKey(m => m.Id);


            this.HasRequired(s => s.Amortizacion)
            .WithMany(c => c.PagosAmortizacion)
            .HasForeignKey(s => s.AmortizacionId_FK);

            this.HasRequired(s => s.Pago)
            .WithMany(c => c.PagosAmortizacion)
            .HasForeignKey(s => s.PagoId_FK);


            this.Property(c => c.FechaPago).IsRequired();
            this.Property(c => c.MontoPago).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CanalPago).IsRequired();

            this.Property(c => c.PagoCobertura).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();




        }
    }
}
