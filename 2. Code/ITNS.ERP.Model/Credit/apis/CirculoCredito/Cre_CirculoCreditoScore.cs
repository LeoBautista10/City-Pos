using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoScore : CommonTableTrackingWithId
    {
        public string NombreScore { get; set; }
        public int? valor { get; set; }
        public virtual ICollection<Cre_CirculoCreditoScoreRazones> CC_Razones { get; set; }

        public int? Cre_CirculoCredito_FK { get; set; }
        public virtual CreCirculoCredito CirculoCredito { get; set; }

        public Cre_CirculoCreditoScore() { }

    }
}
