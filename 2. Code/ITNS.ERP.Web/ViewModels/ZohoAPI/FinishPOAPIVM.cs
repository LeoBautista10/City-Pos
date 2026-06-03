using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ZohoAPI
{
    public class FinishPOAPIVM
    {
  
            public string RFC { get; set; }
            public string orden_venta { get; set; }
            public string orden_trabajo { get; set; }
            public DateTime fecha_creacion { get; set; }
            public string nombre_creador { get; set; }
            public List<FinishPOAPIVMItem> items { get; set; }
    }

    public class FinishPOAPIVMItem
    {
        public string ID_Zoho { get; set; }
        public string articulo_SKU { get; set; }
        public decimal cantidad_producida { get; set; }
        public decimal costo_unitario_total { get; set; }
        public decimal costo_materiales { get; set; }
        public decimal costo_mano_obra { get; set; }
        public decimal costo_maquinas { get; set; }
    }
}