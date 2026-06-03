using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios_File_Support : CommonTableTrackingWithId
    {
        public Folios_File_Support() { }
        public int FolioId_FK { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string Comment { get; set; }
        public virtual Folios Folios { get; set; }
    }
}
