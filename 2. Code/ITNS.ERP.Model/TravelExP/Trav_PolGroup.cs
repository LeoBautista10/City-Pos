using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_PolGroup : CommonTableTrackingWithId
    {
        public Trav_PolGroup()
        {
            this.Trav_PolItem = new HashSet<Trav_PolItem>();
        }

        public DateTime DatePolicy { get; set; }
        public int Trav_CardId_FK { get; set; }

        public virtual Trav_Card  Trav_Card {get;set;}
        public virtual ICollection<Trav_PolItem> Trav_PolItem { get; set; } 
    }
}
