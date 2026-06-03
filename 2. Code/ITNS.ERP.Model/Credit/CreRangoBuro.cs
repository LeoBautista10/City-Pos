using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CreRangoBuro : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public double CalifMin { get; set; }
        public double CalifMax { get; set; }
        public decimal MaxCredito { get; set; }
        public decimal? Profit { get; set; }
        public decimal? Interest { get; set; }
        public int ProductoId_FK { get; set; }
        public virtual CreProducto Producto { get; set; }

    }

}
