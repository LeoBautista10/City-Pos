using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_FacturacionDetalleVentaConfiguration : EntityTypeConfiguration<CreFacturacionDetalleVenta>
    {
        public Cre_FacturacionDetalleVentaConfiguration() {

            this.ToTable("Tb_Cre_FacturacionDetalleVenta");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Article)
            .WithMany(c => c.DetalleVentaFacturacion)
            .HasForeignKey(s => s.ArticleId_FK);

            this.Property(c => c.CreFacturacionSolicitudId_FK).IsRequired();
            this.Property(c => c.Cantidad).IsRequired();
            this.Property(c => c.Descripcion).IsRequired();
            this.Property(c => c.ValorUnitario).IsRequired();
            this.Property(c => c.Importe).IsRequired();
            this.Property(c => c.IVA).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
