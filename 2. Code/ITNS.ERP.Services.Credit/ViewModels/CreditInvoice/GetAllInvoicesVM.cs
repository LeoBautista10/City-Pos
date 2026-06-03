using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CreditInvoice
{
    public class GetAllInvoicesVM
    {
        public int Id { get; set; }
        public CreFacturacionEstatus? Estatus { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public string NombreDocumento { get; set; }
        public string NombreCFDI { get; set; }
        public int? IdFactura { get; set; }
        public string Observaciones { get; set; }
        public decimal Total { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal PorcentajeIVA { get; set; }

        public DateTime FechaCreacion { get; set; }

        public bool LesPago { get; set; }
        public string UUIDRefFactura { get; set; }
        public string CreditoId { get; set; }

        public GetAllInvoicesVM(){ }
        public GetAllInvoicesVM(CreFacturacionSolicitud FacturacionSolicitud)
        {
            this.Id = FacturacionSolicitud.Id;
            this.Estatus = FacturacionSolicitud.Estatus;
            this.Folio = FacturacionSolicitud.Folio;
            this.UUID = FacturacionSolicitud.UUID;
            this.NombreDocumento = FacturacionSolicitud.NombreDocumento;
            this.NombreCFDI = FacturacionSolicitud.NombreCFDI;
            this.IdFactura = FacturacionSolicitud.IdFactura;
            this.Observaciones = FacturacionSolicitud.Observaciones;
            this.Total = FacturacionSolicitud.Total;
            this.Subtotal = FacturacionSolicitud.Subtotal;
            this.IVA = FacturacionSolicitud.IVA;
            this.PorcentajeIVA = FacturacionSolicitud.PorcentajeIVA;
            this.FechaCreacion = FacturacionSolicitud.Created_Date;
            this.LesPago = FacturacionSolicitud.CargaId_FK != null;
            this.UUIDRefFactura = FacturacionSolicitud.UUIDRefFactura;
            this.CreditoId = FacturacionSolicitud.CreditoId;

        }

    }

}
