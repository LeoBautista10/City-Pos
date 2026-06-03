using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PickingItem_DataLabel : CommonTableTrackingWithId
    {

        public int PIl_PickingItemId_FK { get; set; }
        public decimal Weight { get; set; }
        public DateTime ProductionDate { get; set; }
        public string ValueLabel { get; set; }
        public int? Pallet { get; set; }


        public virtual PickingListItem PickingListItem { get; set; }
    }
}
