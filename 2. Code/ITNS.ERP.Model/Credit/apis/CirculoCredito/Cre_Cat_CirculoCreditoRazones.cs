using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoRazones : CommonTableTrackingWithId
    {
        public string Razon { get; set; }
        public string Descripcion { get; set; }

        public virtual ICollection<Cre_CirculoCreditoScoreRazones> CC_ScoreRazones { get; set; }
    }
}
