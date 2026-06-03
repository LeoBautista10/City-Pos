using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailDownPaymentPercentages:CommonTableTracking
    {
        public int Cat_GroupId_FK { get; set; }
        public decimal Percentage { get; set; }
        public int Days { get; set; }
        public string Description { get; set; }

        public virtual Group Group { get; set; }
    }
}
