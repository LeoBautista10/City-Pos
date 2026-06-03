using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations.Credit
{
    class Cre_FacturacionSolicitudConfiguration : EntityTypeConfiguration<CreFacturacionSolicitud>
    {
        public Cre_FacturacionSolicitudConfiguration() {

            this.ToTable("Tb_Cre_FacturacionSolicitud");

            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
            .WithMany(c => c.SolicitudFacturacionCredito)
            .HasForeignKey(s => s.Cat_CompanyId_FK);

            this.HasRequired(s => s.Bank)
            .WithMany(c => c.SolicitudesFacturacionCredito)
            .HasForeignKey(s => s.BankId_FK);

            this.HasRequired(s => s.Customer)
            .WithMany(c => c.SolicitudesFacturacionCredito)
            .HasForeignKey(s => s.CustomerId_FK);

            this.HasRequired(s => s.Warehouse)
            .WithMany(c => c.SolicitudesFacturacionCredito)
            .HasForeignKey(s => s.WarehouseId_FK);

            this.HasRequired(s => s.TypeInvoice)
            .WithMany(c => c.SolicitudesFacturacionCredito)
            .HasForeignKey(s => s.TypeInvoiceId_FK);

            this.HasRequired(s => s.SAT_TypeDocument)
            .WithMany(c => c.SolicitudesFacturacionCredito)
            .HasForeignKey(s => s.SAT_TypeDocumentId_FK);

            this.Property(c => c.Empresa).IsRequired();
            this.Property(c => c.Estatus).IsRequired();

            this.Property(c => c.CustomerId_FK).IsRequired();
            this.Property(c => c.WarehouseId_FK).IsRequired();

            this.Property(c => c.BankId_FK).IsRequired();

            this.Property(c => c.Subtotal).IsRequired();
            this.Property(c => c.IVA).IsRequired();
            this.Property(c => c.PorcentajeIVA).IsRequired();
            this.Property(c => c.Total).IsRequired();

            this.Property(c => c.TypeInvoiceId_FK).IsRequired();
            this.Property(c => c.SAT_TypeDocumentId_FK).IsRequired();

            this.Property(c => c.Cat_CompanyId_FK).IsRequired();

            this.Property(c => c.IdFactura).IsOptional();
            this.Property(c => c.Observaciones).IsOptional();

            this.Property(c => c.CargaId_FK).IsOptional();

            this.Property(c => c.Folio).IsOptional().HasMaxLength(100);
            this.Property(c => c.UUID).IsOptional().HasMaxLength(100);
            this.Property(c => c.Path).IsOptional().HasMaxLength(100);
            this.Property(c => c.NombreDocumento).IsOptional().HasMaxLength(100);
            this.Property(c => c.NombreCFDI).IsOptional().HasMaxLength(100);

            this.Property(c => c.UUIDRefFactura).IsOptional().HasMaxLength(100);
            this.Property(c => c.CreditoId).IsOptional().HasMaxLength(100);

            this.Property(c => c.SrcRef).IsOptional().HasMaxLength(50);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
