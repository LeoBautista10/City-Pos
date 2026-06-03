using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CreProdPlazos : CommonTableTrackingWithId
    {
        public int SemanasPlazo { get; set; }
        public bool Activo { get; set; }
        public decimal? InteresOrdinarioAnual { get; set; }

        public int ProductoId_FK { get; set; }
        public virtual CreProducto Producto { get; set; }

    }

}
