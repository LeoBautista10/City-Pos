using ITNS.ERP.Model.System.enums.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Folios_Log_Breathalyser:CommonTableTrackingWithId
    {
        public int FolioLogId_FK { get; set; }
        public int FolioBreathalyserId_FK { get; set; }
        public BreathalyzerStatus? EntryStatus { get; set; }
        public BreathalyzerStatus ExitStatus { get; set; }
        
        public Folios_Log Folios_Log { get; set; }
        public Folios_Breathalyser Folios_Breathalyser { get; set; }

    }
}
