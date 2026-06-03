using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ExpenseType:CommonCat
    {
        public ExpenseType()
        {
            this.PettyCashRequest_ExpenseReportItems = new HashSet<PettyCashRequest_ExpenseReportItems>();
        }
        public virtual Company Company { get; set; }

        public virtual ICollection<PettyCashRequest_ExpenseReportItems> PettyCashRequest_ExpenseReportItems { get; set; }
    }
}
