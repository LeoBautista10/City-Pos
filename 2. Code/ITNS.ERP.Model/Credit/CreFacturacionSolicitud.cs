using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreFacturacionSolicitud : CommonTableTrackingWithId
    {
        public CreFacturacionSolicitud()
        {
            this.DetalleVenta = new HashSet<CreFacturacionDetalleVenta>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();

        }

        public CreFacturacionEmpresa Empresa { get; set; }
        public CreFacturacionEstatus Estatus { get; set; }
        public string Folio { get; set; }
        public string UUID { get; set; }
        public string Path { get; set; }
        public string NombreDocumento { get; set; }
        public string NombreCFDI { get; set; }

        public string UUIDRefFactura { get; set; }
        public int IdFactura { get; set; }
        public decimal Total { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal PorcentajeIVA { get; set; }
        public string Observaciones { get; set; }

        public int? CargaId_FK { get; set; }

        public string SrcRef { get; set; }

        public int Cat_CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }

        public int TypeInvoiceId_FK { get; set; }
        public virtual TypeInvoice TypeInvoice { get; set; }

        public int SAT_TypeDocumentId_FK { get; set; }
        public virtual SAT_TypeDocument SAT_TypeDocument { get; set; }

        public int CustomerId_FK { get; set; }
        public virtual Customer Customer { get; set; }

        public int WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set;}


        public int BankId_FK { get; set; }
        public virtual Bank Bank { get; set; }
        public string CreditoId { get; set; }
        public virtual ICollection<CreFacturacionDetalleVenta> DetalleVenta { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }

    }
}
