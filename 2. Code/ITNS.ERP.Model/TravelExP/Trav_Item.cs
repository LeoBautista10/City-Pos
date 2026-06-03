using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_Item : CommonTableTrackingWithId
    {
        public Trav_Item()
        {
            this.Trav_Log = new HashSet<Trav_Log>();
            this.Trav_re_Invoice_Item = new HashSet<Trav_re_Invoice_Item>();
            this.Trav_re_User_Item = new HashSet<Trav_re_User_Item>();
            this.Trav_PolItem = new HashSet<Trav_PolItem>();
        }
        public ITNS.ERP.Model.System.enums.TravelExP.StatusTravelExP Status { get; set; }   

        public int Folio { get; set; }
        public int Trav_CardId_FK { get; set; }
         
        public decimal Total { get; set; }
        public DateTime DateBank { get; set; }
        public string Concept { get; set; } 
        public string Comments { get; set; }
        public string CommentsManager { get; set; }
        public bool AllCC { get; set; }

        public virtual Trav_Card Trav_Card { get; set; }
        public virtual ICollection<Trav_PolItem> Trav_PolItem { get; set; }
        public virtual ICollection<Trav_Log> Trav_Log { get; set; }
        public virtual ICollection<Trav_re_Invoice_Item> Trav_re_Invoice_Item { get; set; }
        public virtual ICollection<Trav_re_User_Item> Trav_re_User_Item { get; set; }

    }
}
