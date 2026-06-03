using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CrePlazos : CommonTableTrackingWithId
    {
        public int SemanasPlazo { get; set; }
        public decimal? InteresOrdinarioAnual { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

    }

}
