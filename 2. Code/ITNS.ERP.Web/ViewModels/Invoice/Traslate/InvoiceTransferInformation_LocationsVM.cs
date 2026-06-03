using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.Traslate
{
    public class InvoiceTransferInformation_LocationsVM
    {
        public int? Index { get; set; }
        public int? CFDI_InvoiceTransferInformationId { get; set; }
        public Model.System.enums.CartaPorteTipoUbicacion TipoUbicacion { get; set; }
        public string TipoUbicacionText { get; set; }
        public string ID_Ubicacion { get; set; } //Generar en automatico, agregar arconimo OR=origen, DE=Destino
        public string RFC_RemitenteDestinatario { get; set; }
        public string NombreRemitenteDestinatario { get; set; }
        public string NumRegIdTrib { get; set; }
        public int? ResidenciaFiscalId { get; set; }//ResidenciaFiscal
        public string ResidenciaFiscal { get; set; }
        public DateTime? FechaHora_SalidaLlegada { get; set; }
        public string HoraSalidaLlegada { get; set; }
        public string _FechaHora_SalidaLlegada { get; set; }
        public decimal? DistanciaRecorrida { get; set; }
        //Datos Domicilio
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string Colony { get; set; }
        public int? CityId { get; set; }
        public string City { get; set; }
        public int? StateId { get; set; }
        public string State { get; set; }
        public int? CountryId { get; set; }
        public string Country { get; set; }
        public string Reference { get; set; }
        public string PostalCode { get; set; }

        public string Domicilio { get; set; }
        public int? WarehouseId { get; set; }
        public string WarehouseName { get; set; }

        public InvoiceTransferInformation_LocationsVM(Model.CFDI_InvoiceTransferInformation_Locations locations) {
            this.CFDI_InvoiceTransferInformationId = locations.CFDI_InvoiceTransferInformationId_FK;
            this.TipoUbicacionText = locations.TipoUbicacion == Model.System.enums.CartaPorteTipoUbicacion.Origen ? Resource.Origin : Resource.Destiny;
            this.TipoUbicacion = locations.TipoUbicacion;
            this.ID_Ubicacion = locations.ID_Ubicacion;
            this.RFC_RemitenteDestinatario = locations.RFC_RemitenteDestinatario;
            this.NombreRemitenteDestinatario = locations.NombreRemitenteDestinatario;
            this.NumRegIdTrib = locations.NumRegIdTrib;
            this.ResidenciaFiscalId = locations.ResidenciaFiscalId_FK;

            this.FechaHora_SalidaLlegada = locations.FechaHora_SalidaLlegada;
            this.HoraSalidaLlegada = string.Format("{0:hh:mm tt}", locations.FechaHora_SalidaLlegada);
            this.DistanciaRecorrida = locations.DistanciaRecorrida;
            this.Street = locations.Street;
            this.OutdoorNumber = locations.OutdoorNumber;
            this.InteriorNumber = locations.InteriorNumber;
            this.Colony = locations.Colony;
            this.CityId = locations.CityId_FK;
            this.City = locations.City?.Name;
            this.StateId = locations.City.Cat_StateId_FK;
            this.State = locations.City?.State.Name;
            this.CountryId = locations.City?.State?.Cat_CountryId_FK;
            this.Country = locations.City?.State?.Country.Name;
            this.PostalCode = locations.PostalCode;

            this.Domicilio = locations.FullAddress;
                /*string.Format("{1} #{2}, #{3} {4} {5} {6} CP {7}", this.Street, this.OutdoorNumber,
                this.InteriorNumber, this.Colony, locations.City?.Name, locations.City?.State?.Name,
                locations.City?.State?.Country?.Name, this.PostalCode);*/

        }
        public InvoiceTransferInformation_LocationsVM() { }
    }
}