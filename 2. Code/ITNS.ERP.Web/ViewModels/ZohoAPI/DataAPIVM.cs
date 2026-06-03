using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.ZohoAPI
{
    public class DataAPIVM
    {
        public string RFC { get; set; }
        public string nombre_creador { get; set; }
        public List<DataItemAPIVM> items { get; set; }

        public DataAPIVM()
        {
            
        }


    }
    public class DataItemAPIVM
    {
        public string ID_Zoho { get; set; }
        public string articulo_SKU { get; set; }
        public string lote { get; set; }
        public string codigo_alamacen { get; set; }
        public DateTime fecha_creacion { get; set; }
        public decimal cantidad { get; set; }
    }

}