using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SaleFiles : CommonTableTrackingWithId
    {
        public SaleFiles() { }
        public int SA_SaleId_FK  { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }
        public int? PickingListId_FK { get; set; }


        public virtual Sale Sale { get; set; }
        public virtual PickingList PickingList { get; set; }
    }
}
