using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_ArticuloCandadoConfiguration : EntityTypeConfiguration<CreArticulo_Candado>
    {
        public Cre_ArticuloCandadoConfiguration() {

            this.ToTable("Tb_Cre_Articulo_Candado");

            this.HasKey(rel => new { rel.ArticuloId, rel.CandadoId});

            this.HasRequired<CreArticulo>(rel => rel.Articulo)
                .WithMany(articulo => (System.Collections.Generic.ICollection<CreArticulo_Candado>)articulo.ArticuloCandado)
                .HasForeignKey<int>(rel => rel.ArticuloId);

            this.HasRequired<CreCandado>(rel => rel.Candado)
                .WithMany(candado => candado.CreArticulo_Candado)
                .HasForeignKey<int>(rel => rel.CandadoId);
        }
    }
}
