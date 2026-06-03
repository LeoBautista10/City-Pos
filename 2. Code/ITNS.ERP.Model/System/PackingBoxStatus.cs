using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBoxStatus
    {
        public PackingBoxStatus()
        {
            this.PackingBox = new HashSet<PackingBox>();
            this.PackingBoxLog = new HashSet<PackingBoxLog>();
        }

        public int Id { get; set; }
        public string Name { get; set; }  
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<PackingBox> PackingBox { get; set; }
        public virtual ICollection<PackingBoxLog> PackingBoxLog { get; set; }
    }
}