using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CFDI_InvoiceTransferInformation_Locations: CommonTableTrackingWithId
    {
        public int CFDI_InvoiceTransferInformationId_FK { get; set; }
        public CartaPorteTipoUbicacion TipoUbicacion { get; set; } 
        public string ID_Ubicacion { get; set; } //Generar en automatico, agregar arconimo OR=origen, DE=Destino
        public string RFC_RemitenteDestinatario { get; set; }  
        public string NombreRemitenteDestinatario { get; set; }
        public string NumRegIdTrib { get; set; }
        public int? ResidenciaFiscalId_FK { get; set; }//ResidenciaFiscal
        //public string ResidenciaFiscal { get; set; }


        public DateTime FechaHora_SalidaLlegada { get; set; }
        public decimal DistanciaRecorrida { get; set; }

        //Datos Domicilio
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string Colony { get; set; }
        public int CityId_FK { get; set; }
        public string Reference { get; set; }
        public string PostalCode { get; set; }

        public string FullAddress
        {
            get {
                return  string.Format("{1} #{2}, #{3} {4} {5} {6} CP {7}", this.Street, this.OutdoorNumber,
                this.InteriorNumber, this.Colony, this.City?.Name, this.City?.State?.Name,
                this.City?.State?.Country?.Name, this.PostalCode);
            }
        }
        public virtual City City { get; set; }
        public virtual Country Country { get; set; }
        public virtual CFDI_InvoiceTransferInformation CFDI_InvoiceTransferInformation { get; set; }

    }
}
