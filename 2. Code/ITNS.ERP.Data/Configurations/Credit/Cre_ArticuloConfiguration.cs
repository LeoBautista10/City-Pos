using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloConfiguration : EntityTypeConfiguration<CreArticulo>
    {
        public Cre_ArticuloConfiguration() {

            this.ToTable("Tb_Cre_Articulo");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Marca)
            .WithMany(c => c.Articulos)
            .HasForeignKey(s => s.MarcaId_FK);

            this.HasOptional(s => s.CandadoAsignado)
            .WithMany(c => c.Articulos)
            .HasForeignKey(s => s.CandadoId_FK);

            this.HasOptional(s => s.TipoProducto)
            .WithMany(c => c.Articulos)
            .HasForeignKey(s => s.TipoProductoId_FK);

            this.Property(c => c.Codigo).IsRequired().HasMaxLength(25);
            this.Property(c => c.Modelo).IsRequired().HasMaxLength(50);

            this.Property(c => c.Activo).IsRequired();
            this.Property(c => c.RequiereCandado).IsRequired();
            this.Property(c => c.SistemaOperativo).IsOptional();
            this.Property(c => c.CreProductoId_FK).IsOptional();

            this.Property(c => c.PrecioListaSugerido).IsOptional();
            this.Property(c => c.PrecioMaximo).IsOptional();
            this.Property(c => c.PrecioMinimo).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

            

        }
    }
}
