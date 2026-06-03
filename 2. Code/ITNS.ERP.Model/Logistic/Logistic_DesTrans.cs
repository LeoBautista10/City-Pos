using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Logistic_DesTrans : CommonTableTrackingWithId
    {
        public Logistic_DesTrans()
        { }

        public int Logistic_DestinyId_FK { get; set; }
        public int  TransferId_FK { get; set; }

        public virtual Transfer Transfer { get; set; }
        public virtual Logistic_Destiny Logistic_Destiny { get; set; }
    }
}


