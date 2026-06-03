using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class Cre_VentaCancelada : CommonTableTrackingWithId
    {
        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public string Marca { get; set;}
        public string Modelo { get; set; }
        public string IMEI { get; set; }

        public int WarehouseId_FK { get; set; }
        public virtual Warehouse Warehouse { get; set; }

        public int VendedorId_FK { get; set; }
        public virtual User Vendedor { get; set; }

        public string CausaCancelacion { get; set; }

        public int? CreCatMotivoVentaCanceladaId_FK { get; set; }
        public virtual CreCatMotivoVentaCancelada Motivo { get; set; }

    }
}
