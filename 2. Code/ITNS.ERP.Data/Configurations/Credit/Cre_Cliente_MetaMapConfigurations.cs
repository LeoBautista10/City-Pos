using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_Cliente_MetaMapConfigurations : EntityTypeConfiguration<CreCliente_MetaMap>
    {
        public Cre_Cliente_MetaMapConfigurations() {

            this.ToTable("Tb_Cre_Cliente_MetaMap");

            this.HasKey(rel => new { rel.ClienteId, rel.MetaMapReferenciaId, rel.MetaMapReferencia});

            this.HasRequired<CreCliente>(rel => rel.Cliente)
                .WithMany(cliente => cliente.CreCliente_MetaMap)
                .HasForeignKey<int>(rel => rel.ClienteId);

            this.HasRequired<Cre_MetaMapReferencia>(rel => rel.MetaMap)
                .WithMany(metaMap => metaMap.CreCliente_MetaMap)
                .HasForeignKey(rel => new { rel.MetaMapReferenciaId, rel.MetaMapReferencia});



        }
    }
}
