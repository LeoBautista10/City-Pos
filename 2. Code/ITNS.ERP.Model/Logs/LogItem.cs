
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LogItem : CommonTableTrackingWithId
    {
        public LogItem() { }
        public int LogId_FK { get; set; }
        public string ItemId { get; set; }//
        public string SKU { get; set; } // SKU item
        public string Serie { get; set; }
        public string Extra1 { get; set; }
        public string Extra2 { get; set; }
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }
        public virtual Log Log { get; set; }
    }
}
