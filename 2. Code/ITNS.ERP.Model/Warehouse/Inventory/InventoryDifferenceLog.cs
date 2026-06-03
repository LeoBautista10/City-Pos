using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class InventoryDifferenceLog : CommonTableTrackingWithId
    {
        public int InventoryDifferenceId_Fk { get; set; }
        public decimal OldMissing { get; set; }
        public decimal NewMissing { get; set; }
        public decimal OldSpare { get; set; }
        public decimal NewSpare { get; set; }
        public string Comments { get; set; }
        public virtual InventoryDifference InventoryDifference { get; set; }

        public virtual User User { get; set; }
    }
}
