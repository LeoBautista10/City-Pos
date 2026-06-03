using ITNS.ERP.Model.System.enums;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MaintenanceLog : CommonTableTrackingWithId
    {
        public MaintenanceLog()
        {
            this.MaintenanceLogFile = new HashSet<MaintenanceLogFile>();
        }

        public int MA_MaintenanceId_FK { get; set; }
        public string Description { get; set; }
        public int Sys_MaintenanceStatusId_FK { get; set; }

        public EventType? EventTypeEnum { get; set; }
        public decimal? Hours { get; set; }
        public virtual Maintenance Maintenance { get; set; }
        public virtual MaintenanceStatus MaintenanceStatus { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<MaintenanceLogFile> MaintenanceLogFile { get; set; }
    }
}
