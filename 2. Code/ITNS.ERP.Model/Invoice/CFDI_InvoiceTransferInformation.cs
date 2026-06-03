using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{ 
    /*
     Este modelo sirve para construir el complemento de carta Porte
     */
   public class CFDI_InvoiceTransferInformation:CommonTableTracking
    {
        public CFDI_InvoiceTransferInformation()
        {
            this.CFDI_InvoiceTransferInformation_Locations = new HashSet<CFDI_InvoiceTransferInformation_Locations>();
            this.CFDI_InvoiceTransferInformation_Goods = new HashSet<CFDI_InvoiceTransferInformation_Goods>();

        }

        public int CFDI_InvoiceId_FK { get; set; }
        public int? AutoTransporteId_FK { get; set; }
        public int? IdentificacionVehicularId_FK { get; set; }
        public int? SeguroId_FK { get; set; }
        public int? RemolqueId_FK { get; set; }
        public int? TiposFiguraTransporteId_FK { get; set; }
        
        //Mercancias Nodo
        public decimal? PesoBrutoTotal { get; set; }
        //public string UnidadPeso { get; set; }
        public int? UnitOfMeasureId_FK { get; set; }
        public int? NumTotalMercancias { get; set; }

        public bool InternationalTransport { get; set; }
        public bool EntradaSalidaMerc { get; set; }//Entrada true
        public int? CountryOriginOrDestinationId_FK { get; set; }
        public int? ViaEntradaSalidaId_FK { get; set; }
        public decimal? DistanciaRecorrida { get; set; }//TotalDistanciaRecorrida { get; set; }//Total
        public int? Sys_SAT_CPorteReginemAduaneroId_FK { get; set; }
        public string IdCCP { get; set; }

        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual AutoTransporte AutoTransporte { get; set; }
        public virtual IdentificacionVehicular IdentificacionVehicular { get; set; }
        public virtual Seguros Seguros { get; set; }
        public virtual Remolques Remolques { get; set; }
        public virtual TiposFigura TiposFigura { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual Country Country { get; set; }
        public virtual SAT_CPorte_CveTransporte SAT_CPorte_CveTransporte { get; set; }
        public virtual  SAT_CPorte_regimenAduanero SAT_CPorte_RegimenAduanero { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Locations> CFDI_InvoiceTransferInformation_Locations { get; set; }
        public virtual ICollection<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
    }
}
