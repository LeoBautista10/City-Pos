using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_re_User_Item
    {
        public Trav_re_User_Item() { }
        public int Admin_UserId_FK { get; set; }
        public int Trav_ItemId_FK { get; set; }
        public decimal Total { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TravItemReject Status { get; set; }

        public virtual User User { get; set; }
        public virtual Trav_Item Trav_Item { get; set; }
    }
}
