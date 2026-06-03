using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CelFotosConfiguration : EntityTypeConfiguration<CreCelFotos>
    {
        public Cre_CelFotosConfiguration() {

            this.ToTable("Tb_Cre_CelFotos");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Dispositivo)
            .WithMany(c => c.CelFotos)
            .HasForeignKey(s => s.DispositivoId_FK);


            this.Property(c => c.Nombre).IsRequired().HasMaxLength(500);
            this.Property(c => c.FotoPath).IsRequired().HasMaxLength(500);
            this.Property(c => c.Activo).IsRequired();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
