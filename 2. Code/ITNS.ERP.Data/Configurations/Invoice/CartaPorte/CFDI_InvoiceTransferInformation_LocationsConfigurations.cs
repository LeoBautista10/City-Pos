using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceTransferInformation_LocationsConfigurations: EntityTypeConfiguration<CFDI_InvoiceTransferInformation_Locations>
    {
        public CFDI_InvoiceTransferInformation_LocationsConfigurations()
        {

            this.ToTable("Tb_CFDI_InvoiceTransferInformation_Locations");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.CFDI_InvoiceTransferInformation)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Locations)
                .HasForeignKey(s => s.CFDI_InvoiceTransferInformationId_FK);

            this.HasOptional(s => s.Country)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Locations)
                .HasForeignKey(s => s.ResidenciaFiscalId_FK);

            this.HasRequired(s => s.City)
                .WithMany(c => c.CFDI_InvoiceTransferInformation_Locations)
                .HasForeignKey(s => s.CityId_FK);

            this.Property(c => c.TipoUbicacion).IsRequired();
            this.Property(c => c.ID_Ubicacion).IsRequired().HasMaxLength(10);

            this.Property(c => c.RFC_RemitenteDestinatario).IsOptional().HasMaxLength(15);
            this.Property(c => c.NombreRemitenteDestinatario).IsOptional().HasMaxLength(120);
            this.Property(c => c.NumRegIdTrib).IsOptional().HasMaxLength(40);
            this.Property(c => c.FechaHora_SalidaLlegada).IsRequired();
            this.Property(c => c.DistanciaRecorrida).IsRequired().HasPrecision(18,2);

            this.Property(c => c.Street).IsOptional().HasMaxLength(100);//pasarlo a opcional
            this.Property(c => c.OutdoorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.InteriorNumber).IsOptional().HasMaxLength(10);
            this.Property(c => c.Colony).IsOptional().HasMaxLength(120);//opcional
            this.Property(c => c.Reference).IsOptional().HasMaxLength(250);
            this.Property(c => c.PostalCode).IsRequired().HasMaxLength(12);

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Created_User).IsRequired();
            this.Property(a => a.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();


        }
    }
}
