using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class MaintenanceLogFile : CommonTableTrackingWithId
    {
        public int Tb_MA_MaintenanceLogId_Fk { get; set; }
        public int Tb_MA_MaintenanceFileId_Fk { get; set; }

        public virtual MaintenanceLog MaintenanceLog { get; set; }
        public virtual MaintenanceFile MaintenanceFile { get; set; }
    }
}
