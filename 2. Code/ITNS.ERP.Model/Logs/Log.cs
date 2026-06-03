using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Log : CommonTableTrackingWithId
    {
        public Log()
        {
            this.LogItem = new HashSet<LogItem>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public string Folio { get; set; }
        public bool AddModify { get; set; }//Add=true Modifi=false
        public bool OperationSuccessful { get; set; }
        public string Comments { get; set; }
        public LogType LogType { get; set; }

        public virtual ICollection<LogItem> LogItem { get; set; }
        public virtual Company Company { get; set; }
      
    }
}
