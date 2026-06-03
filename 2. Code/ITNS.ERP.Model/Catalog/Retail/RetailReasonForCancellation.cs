using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailReasonForCancellation : CommonCat
    {

        public RetailReasonForCancellation()
        {
            this.SA_POS = new HashSet<SA_POS>();
        }
        public TypeOperation_CancelReason TypeOperation_CancelReason { get; set; }
        public virtual Company Company { get; set; }

        public virtual ICollection<SA_POS> SA_POS { get; set; }
        
    }
}
