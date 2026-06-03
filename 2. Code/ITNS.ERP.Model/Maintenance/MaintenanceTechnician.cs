using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public  class MaintenanceTechnician : CommonTableTrackingWithId
    {
        public int MA_MaintenanceId_FK { get; set; }
        public int TechnicianId_FK { get; set; }
        public bool Active { get; set; }
        public bool IsPrincipal { get; set; }
       
        public virtual Maintenance Maintenance { get; set; }
        public virtual User User { get; set; }

    }
}
