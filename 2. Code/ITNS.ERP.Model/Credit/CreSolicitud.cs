using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreSolicitud : CommonTableTrackingWithId
    {
        public int ClienteId_FK { get; set; }
        public int ProductoId_FK { get; set; }
        public int? EvaluacionHistoricoId_FK { get; set; }
        public int? CreditoId_FK { get; set; }
        public int WarehouseId_FK { get; set; }
        public int CompanyId_FK { get; set; }
        public int VendedorId_FK { get; set; }
        public string Resultado { get; set; }
        public EstatusSolicitudCredito? Estatus { get; set; }

        public virtual CreProducto Producto { get; set; }
        public virtual CreCliente Cliente { get; set; }
        public virtual CreEvaluacionHistorico EvaluacionHistorico { get; set; }
        public virtual CreCredito Credito { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Company Company { get; set; }
        public virtual User Vendedor { get; set; }



    }

}
