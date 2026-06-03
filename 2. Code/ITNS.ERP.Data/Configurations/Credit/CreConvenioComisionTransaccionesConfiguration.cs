using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Credit
{
    class CreConvenioComisionTransaccionesConfiguration : EntityTypeConfiguration<CreConvenioComisionTransacciones>
    {
        public CreConvenioComisionTransaccionesConfiguration()
        {

            this.ToTable("Tb_Cre_ConvenioComisionTransacciones");

            this.HasKey(m => m.Id);

            this.HasRequired(x => x.Cre_Convenio)
            .WithMany(x => x.CreConvenioComisionTransacciones)
            .HasForeignKey(x => x.Cre_ConvenioId_FK);

            this.HasRequired(x => x.Cre_Socio)
            .WithMany(x => x.CreConvenioComisionTransacciones)
            .HasForeignKey(x => x.Cre_SocioId_FK);

            this.HasRequired(x => x.Warehouse)
           .WithMany(x => x.CreConvenioComisionTransacciones)
           .HasForeignKey(x => x.WarehouseId_FK);

            this.HasOptional(x => x.Cre_Credito)
           .WithMany(x => x.CreConvenioComisionTransacciones)
           .HasForeignKey(x => x.Cre_CreditoId_FK);

            this.HasOptional(x => x.Vendedor)
            .WithMany(x => x.CreConvenioComisionTransacciones)
            .HasForeignKey(x => x.VendedorId_FK);

            this.Property(c => c.TipoOperacion).IsRequired();
            this.Property(c => c.EntidadDestino).IsRequired();
            this.Property(c => c.TipoEvento).IsRequired();

            this.Property(c => c.Descripcion).IsRequired().HasMaxLength(100);
            this.Property(c => c.TipoMonto).IsRequired(); ;
            this.Property(c => c.Monto).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.MontoOperado).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Conciliado).IsRequired();
            this.Property(c => c.Cancelada).IsRequired();

            this.Property(c => c.CanalPago).IsOptional();

            this.Property(c => c.Marca).IsOptional().HasMaxLength(300);
            this.Property(c => c.Modelo).IsOptional().HasMaxLength(300);
            this.Property(c => c.IMEI).IsOptional().HasMaxLength(50);
            this.Property(c => c.NombreVendedor).IsOptional().HasMaxLength(300);
            this.Property(c => c.Semanalidades).IsOptional();
            this.Property(c => c.ProductoCredito).IsOptional().HasMaxLength(300);

            this.Property(c => c.FechaConciliacion).IsOptional();

            this.HasOptional(x => x.UserAutorizaConciliacion)
            .WithMany(x => x.CreConvenioComisionTransaccionesUserConciliacion)
            .HasForeignKey(x => x.UserAutorizaConciliacionId_FK);


            this.Property(c => c.FechaRevision).IsOptional();

            this.HasOptional(x => x.UserAutorizaRevision)
            .WithMany(x => x.CreConvenioComisionTransaccionesUserRevision)
            .HasForeignKey(x => x.UserAutorizaRevisionnId_FK);


            this.HasOptional(x => x.CreFacturacionSolicitud)
                .WithMany(x => x.CreConvenioComisionTransacciones)
                .HasForeignKey(x => x.CreFacturacionSolicitudId_FK);

            this.Property(c => c.Revisado).IsRequired();

            this.Property(c => c.PagoId).IsOptional();


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
