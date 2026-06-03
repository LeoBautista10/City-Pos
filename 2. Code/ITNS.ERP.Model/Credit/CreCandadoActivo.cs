using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreCandadoActivo : CommonTableTrackingWithId
    {
        public CreCandadoActivo()
        {

        }
        public string SistemaOperativo { get; set; }
        public int CreTipoCandadoId_Fk { get; set; }
        public virtual CreTipoCandado CreTipoCandado { get; set; }
    }
}
