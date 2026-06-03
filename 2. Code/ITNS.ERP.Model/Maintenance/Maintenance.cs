using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Maintenance : CommonTableTrackingWithId
    {
        public Maintenance()
        {
            this.MaintenanceLog = new HashSet<MaintenanceLog>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.MaintenanceFile = new HashSet<MaintenanceFile>();
            this.MaintenanceTechnician = new HashSet<MaintenanceTechnician>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int Cat_TypeMaintenanceId_FK { get; set; }
        public int Cat_ObjectMaintenanceId_FK { get; set; }
        public int? Cat_MachineId_FK { get; set; }
        public string Object { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string LessonLearned { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public int Sys_MaintenanceStatusId_FK { get; set; }

        public int? Cat_PriorityId_Fk { get; set; }
        public virtual Company Company { get; set; }
        public virtual TypeMaintenance TypeMaintenance { get; set; }
        public virtual ObjectMaintenance ObjectMaintenance { get; set; }
        public virtual Machine Machine { get; set; }
        public virtual MaintenanceStatus MaintenanceStatus { get; set; }
        public virtual Priority Priority { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<MaintenanceLog> MaintenanceLog { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<MaintenanceFile> MaintenanceFile { get; set; }
        public virtual ICollection<MaintenanceTechnician> MaintenanceTechnician { get; set; }
    }
}
