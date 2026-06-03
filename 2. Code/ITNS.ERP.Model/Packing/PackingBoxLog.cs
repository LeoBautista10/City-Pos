using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBoxLog : CommonTableTrackingWithId
    {
        public PackingBoxLog()
        { }

        public int PackingBoxId_FK { get; set; }
        public int PackingBoxStatusId_FK { get; set; }
        public string Comments { get; set; }

        public virtual PackingBox PackingBox { get; set; }
        public virtual PackingBoxStatus PackingBoxStatus { get; set; }
        public virtual User User { get; set; }
    }
}
