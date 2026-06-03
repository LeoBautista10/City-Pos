using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CreComisiones : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public decimal Costo { get; set; }


        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }



    }

}
