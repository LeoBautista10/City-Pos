using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Logistic_DesPik : CommonTableTrackingWithId
    {
        public Logistic_DesPik()
        { }

        public int Logistic_DestinyId_FK { get; set; }
        public int PIK_PickingListId_FK { get; set; } 

        public virtual PickingList PickingList { get; set; }
        public virtual Logistic_Destiny Logistic_Destiny { get; set; }
    }
}

