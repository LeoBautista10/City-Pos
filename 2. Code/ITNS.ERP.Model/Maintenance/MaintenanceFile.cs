using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MaintenanceFile : CommonTableTrackingWithId
    {
        public MaintenanceFile() 
        {
            this.MaintenanceLogFile = new HashSet<MaintenanceLogFile>();
        }

        public int MA_MaintenanceId_FK { get; set; }
        public string Name { get; set; }

        public virtual Maintenance Maintenance { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<MaintenanceLogFile> MaintenanceLogFile { get; set; }
    }
}
