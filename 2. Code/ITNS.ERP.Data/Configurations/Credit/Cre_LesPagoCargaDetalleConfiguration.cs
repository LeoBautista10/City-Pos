using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_LesPagoCargaDetalleConfiguration : EntityTypeConfiguration<CreLesPagoCargaDetalle>
    {
        public Cre_LesPagoCargaDetalleConfiguration() {

            this.ToTable("Tb_Cre_LesPagoCargaDetalle");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.LesPagoCarga)
            .WithMany(c => c.Detalle)
            .HasForeignKey(s => s.CreLesPagoCargaId_FK);

            this.Property(c => c.ResultadoProcesoFacturacion).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
