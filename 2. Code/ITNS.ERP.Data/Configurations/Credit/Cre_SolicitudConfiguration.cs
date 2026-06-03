using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_SolicitudConfiguration : EntityTypeConfiguration<CreSolicitud>
    {
        public Cre_SolicitudConfiguration() {

            this.ToTable("Tb_Cre_Solicitud");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.CompanyId_FK);

            this.HasRequired(s => s.Warehouse)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.WarehouseId_FK);

            this.HasRequired(s => s.Cliente)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.ClienteId_FK);

            this.HasRequired(s => s.Vendedor)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.VendedorId_FK);

            this.HasRequired(s => s.Producto)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.ProductoId_FK);

            this.HasOptional(s => s.EvaluacionHistorico)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.EvaluacionHistoricoId_FK);

            this.HasRequired(s => s.Vendedor)
            .WithMany(c => c.SolicitudesCredito)
            .HasForeignKey(s => s.VendedorId_FK);

            this.Property(c => c.Resultado).IsOptional().HasMaxLength(500);
            this.Property(c => c.Estatus).IsOptional();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
