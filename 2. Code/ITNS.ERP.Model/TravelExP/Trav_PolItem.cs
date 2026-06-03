using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_PolItem
    {
        public Trav_PolItem() { }
        public int Trav_ItemId_FK { get; set; }
        public int Trav_PolGroupId_FK { get; set; }

        public virtual Trav_Item Trav_Item { get; set; }
        public virtual Trav_PolGroup Trav_PolGroup { get; set; }
    }
}
