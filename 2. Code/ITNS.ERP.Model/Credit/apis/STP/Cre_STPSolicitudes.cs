using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.STP
{
    public class Cre_STPSolicitudes :CommonTableTrackingWithId
    {
        public string ClaveRastreo { get; set; }
        public DateTime FechaOperacion { get; set; }
        public bool Pagada { get; set; } = false;
        public decimal? Monto { get; set;}
        public string ClabeSTP { get; set; }
        public int? IdSTP { get; set; }
    }
}
