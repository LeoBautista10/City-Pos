using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Retail_DownPaymentRanges : CommonTableTrackingWithId
    {

        public Retail_DownPaymentRanges()
        {
            this.Retail_DownPRangeFinancial = new HashSet<Retail_DownPRangeFinancial>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual Company Company { get; set; }
        public virtual ICollection<Retail_DownPRangeFinancial> Retail_DownPRangeFinancial { get; set; }

    }
}
