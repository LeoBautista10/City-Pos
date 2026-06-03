using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ReceptionItem_DataLabel: CommonTableTrackingWithId
    {
        public int RE_ReceptioItemId_FK { get; set; }
        public decimal Weight { get; set; }
        public DateTime ProductionDate { get; set; }
        public string ValueLabel { get; set; }

        public virtual ReceptionItem ReceptionItem { get; set; }

    }
}
