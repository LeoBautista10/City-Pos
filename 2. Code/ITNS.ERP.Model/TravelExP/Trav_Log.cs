using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_Log 
    {
        public Trav_Log() { }
        public ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP Status { get; set; }

        public int Id { get; set; }
        public int Trav_ItemId_FK { get; set; }
        public int Admin_UserId_FK { get; set; } 
        public string Comments { get; set; } 
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }

        public virtual User User { get; set; }
        public virtual Trav_Item Trav_Item { get; set; }

    }
}
