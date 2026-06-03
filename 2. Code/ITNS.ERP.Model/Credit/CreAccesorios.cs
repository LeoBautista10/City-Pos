using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreAccesorios : CommonTableTrackingWithId
    {
        public int InventarioId_FK { get; set; }
        public decimal CostoOriginal { get; set; }
        public decimal PrecioOriginal { get; set; }
        public bool Evaluacion { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }
    }

}
