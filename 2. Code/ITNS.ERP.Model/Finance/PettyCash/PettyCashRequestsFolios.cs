using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class PettyCashRequestsFolios:CommonTableTrackingWithId
    {
        public PettyCashRequestsFolios()
        {
            this.PettyCashRequest_ExpenseReportFolios = new HashSet<PettyCashRequest_ExpenseReportFolios>();
        }
        public int PettyCashRequestId_FK { get; set; }
        public int SVC_FolioId_FK { get; set; }

        public virtual PettyCashRequests PettyCashRequests { get; set; }
        public virtual Folios Folios { get; set; }
        
        public virtual ICollection<PettyCashRequest_ExpenseReportFolios> PettyCashRequest_ExpenseReportFolios { get; set; }
    }
}
