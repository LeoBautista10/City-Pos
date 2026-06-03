using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PackingBox_File : CommonTableTrackingWithId
    {
        public PackingBox_File()
        { }

        public int PB_PackingBoxId_FK { get; set; }
        public string Name { get; set; }

        public virtual PackingBox PackingBox { get; set; }
    }
}