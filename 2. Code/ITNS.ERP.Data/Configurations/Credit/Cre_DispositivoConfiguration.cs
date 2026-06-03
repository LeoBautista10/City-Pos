using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_DispositivoConfiguration : EntityTypeConfiguration<CreDispositivo>
    {
        public Cre_DispositivoConfiguration() {

            this.ToTable("Tb_Cre_Dispositivo");

            this.HasKey(m => m.Id);


            this.HasRequired(s => s.Credito)
            .WithMany(c => c.Dispositivos)
            .HasForeignKey(s => s.CreditoId_FK);


            this.HasOptional(s => s.Candado)
            .WithMany(c => c.Dispositivos)
            .HasForeignKey(s => s.CandadoId_FK);


            this.Property(c => c.Propiedad).IsRequired();
            this.Property(c => c.EstatusBloqueo).IsRequired();
            this.Property(c => c.TipoCel).IsRequired();

            this.Property(c => c.IMEI1).IsRequired().HasMaxLength(50);
            this.Property(c => c.IMEI2).IsOptional().HasMaxLength(50);
            this.Property(c => c.NumSerie).IsOptional().HasMaxLength(50);
            this.Property(c => c.CelCapacidad).IsOptional().HasMaxLength(50);
            this.Property(c => c.CelColor).IsOptional().HasMaxLength(50);
            this.Property(c => c.CelMarca).IsOptional().HasMaxLength(50);
            this.Property(c => c.CelModelo).IsOptional().HasMaxLength(50);
            this.Property(c => c.CelCapacidad).IsOptional().HasMaxLength(50);

            this.Property(c => c.CostoOriginal).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.PrecioOriginal).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.PrecioLista).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.DescripcionPOS).IsOptional();

            this.Property(c => c.Estatus).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

            this.Property(c => c.CelBateria).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelCamaraFrontal).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelCamaraTrasera).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelCapacidad).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelColor).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelHuella).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelMarca).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelModelo).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelPantalla).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelProcesador).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelRAM).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelRed).IsOptional().HasMaxLength(300);
            this.Property(c => c.CelSistemaOperativo).IsOptional().HasMaxLength(300);

            this.Property(c => c.CelArticulo).IsOptional().HasMaxLength(500);



        }
    }
}
