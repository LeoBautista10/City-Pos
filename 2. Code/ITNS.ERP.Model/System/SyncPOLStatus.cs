using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SyncPOLStatus
    {
        public SyncPOLStatus()
        {
            this.SyncPOL = new HashSet<SyncPOL>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<SyncPOL> SyncPOL { get; set; }
    }
}