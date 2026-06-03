using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreConvenioComisionTransacciones : CommonTableTrackingWithId
    {
        public int Cre_ConvenioId_FK { get; set; }
        public virtual Cre_Convenio Cre_Convenio { get; set; }

        public int Cre_SocioId_FK { get; set; }
        public virtual Cre_Socio Cre_Socio { get; set; }

        public int WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public int? Cre_CreditoId_FK { get; set; }
        public virtual CreCredito Cre_Credito { get; set; }

        public TipoOperacionConvenioComisiones TipoOperacion { get; set; }

        public EntidadDestinoConvenioComisiones EntidadDestino { get; set; }
        public TipoEventoConvenioComisiones TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public TipoMontoConvenioComisiones TipoMonto { get; set; }
        public decimal Monto { get; set; }
        public decimal MontoOperado { get; set; }
        public bool Conciliado { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string IMEI { get; set; }

        public int? VendedorId_FK { get; set; }
        public virtual User Vendedor { get; set; }

        public string NombreVendedor { get; set; }

        public int? Semanalidades { get; set; }

        public string ProductoCredito { get; set; }
        public DateTime? FechaConciliacion { get; set; }
        public int? UserAutorizaConciliacionId_FK { get; set; }
        public virtual User UserAutorizaConciliacion { get; set; }

        public bool Revisado { get; set; } = false;
        public DateTime? FechaRevision { get; set; }
        public int? UserAutorizaRevisionnId_FK { get; set; }
        public virtual User UserAutorizaRevision { get; set; }

        public int? CreFacturacionSolicitudId_FK { get; set; }
        public virtual CreFacturacionSolicitud CreFacturacionSolicitud { get; set; }

        public CanalPago? CanalPago { get; set; }
        public bool Cancelada { get; set; } = false;

        public int? PagoId { get; set; }

    }
}
