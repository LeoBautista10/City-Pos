using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class MaintenanceStatus
    {
        public MaintenanceStatus()
        {
            this.Maintenance = new HashSet<Maintenance>();
            this.MaintenanceLog = new HashSet<MaintenanceLog>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Maintenance> Maintenance { get; set; }
        public virtual ICollection<MaintenanceLog> MaintenanceLog { get; set; }
    }
}