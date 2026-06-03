using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSAuditFiles:CommonTableTrackingWithId
    {

        public SA_POSAuditFiles() { }
        public int SA_POSId_FK { get; set; }
        public string FileName { get; set; }
        public int Cat_RetailTypeFileId_FK { get; set; }

        public virtual SA_POS SA_POS { get; set; }
        public virtual RetailTypeFiles RetailTypeFiles { get; set; }
    }
}
