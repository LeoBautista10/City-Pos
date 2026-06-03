using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSSwap:CommonTableTracking
    {
        public int SA_POSId_FK { get; set; }
        public string TAG { get; set; }
        public int? ReasonSwapId_FK { get; set; }
        public string ReasonForReturn { get; set; }

        public virtual SA_POS SA_POS { get; set; }
        
      
    }
}
