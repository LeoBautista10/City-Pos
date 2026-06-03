using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_CandadoConfiguration : EntityTypeConfiguration<CreCandado>
    {
        public Cre_CandadoConfiguration() {

            this.ToTable("Tb_Cre_Candado");

            this.HasKey(m => m.Id);



            this.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(500);
            this.Property(c => c.SistemaOperativo).IsRequired();
            this.Property(c => c.QR).IsRequired();
            this.Property(c => c.QRImagen).IsOptional();
            this.Property(c => c.Activo).IsRequired();
            this.Property(c => c.Vinculacion).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
