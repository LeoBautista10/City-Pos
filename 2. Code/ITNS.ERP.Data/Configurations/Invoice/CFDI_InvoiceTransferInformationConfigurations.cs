using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class CFDI_InvoiceTransferInformationConfigurations : EntityTypeConfiguration<CFDI_InvoiceTransferInformation>
    {
        public CFDI_InvoiceTransferInformationConfigurations()
        {
            this.ToTable("Tb_CFDI_InvoiceTransferInformation");
            this.HasKey(m => m.CFDI_InvoiceId_FK);

            this.HasOptional(a => a.AutoTransporte)
                .WithMany(a => a.CFDI_InvoiceTransferInformation)
                .HasForeignKey(a => a.AutoTransporteId_FK);

            this.HasOptional(a => a.IdentificacionVehicular)
                .WithMany(a => a.CFDI_InvoiceTransferInformation)
                .HasForeignKey(a => a.IdentificacionVehicularId_FK);

            this.HasOptional(a => a.Seguros)
                .WithMany(a => a.CFDI_InvoiceTransferInformation)
                .HasForeignKey(a => a.SeguroId_FK);

            this.HasOptional(a => a.Remolques)
                .WithMany(a => a.CFDI_InvoiceTransferInformation)
                .HasForeignKey(a => a.RemolqueId_FK);

            this.HasOptional(a => a.TiposFigura)
                .WithMany(a => a.CFDI_InvoiceTransferInformation)
                .HasForeignKey(a => a.TiposFiguraTransporteId_FK);

            this.HasOptional(s => s.UnitOfMeasure)
             .WithMany(c => c.CFDI_InvoiceTransferInformation)
             .HasForeignKey(s => s.UnitOfMeasureId_FK);


            this.HasOptional(s => s.Country)
             .WithMany(c => c.CFDI_InvoiceTransferInformation)
             .HasForeignKey(s => s.CountryOriginOrDestinationId_FK);

            this.HasOptional(s => s.SAT_CPorte_CveTransporte)
             .WithMany(c => c.CFDI_InvoiceTransferInformation)
             .HasForeignKey(s => s.ViaEntradaSalidaId_FK);

            this.HasOptional(s => s.SAT_CPorte_RegimenAduanero)
            .WithMany(c => c.CFDI_InvoiceTransferInformation)
            .HasForeignKey(s => s.Sys_SAT_CPorteReginemAduaneroId_FK);

            //rrecorido
            this.Property(u => u.DistanciaRecorrida).IsOptional().HasPrecision(18, 4);

            //mercancias
            this.Property(u => u.PesoBrutoTotal).IsOptional().HasPrecision(18, 3);
            this.Property(u => u.NumTotalMercancias).IsOptional();
            this.Property(u => u.InternationalTransport).IsRequired();
            this.Property(u => u.EntradaSalidaMerc).IsRequired();

            this.Property(u => u.IdCCP).IsOptional().HasMaxLength(40);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
