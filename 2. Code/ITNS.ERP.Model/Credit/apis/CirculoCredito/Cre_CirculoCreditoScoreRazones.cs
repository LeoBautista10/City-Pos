using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoScoreRazones :CommonTableTrackingWithId
    {

        public int? Cre_Cat_CC_Razones_FK { get; set; }
        public virtual Cre_Cat_CirculoCreditoRazones CC_Razones { get; set; }


        public int? Cre_CC_Score_FK { get; set; }
        public virtual Cre_CirculoCreditoScore CC_Score { get; set; }

        public Cre_CirculoCreditoScoreRazones(){ }
    }
}
