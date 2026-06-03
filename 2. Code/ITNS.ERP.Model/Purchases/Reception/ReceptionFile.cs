using ITNS.ERP.Model.System.enums.Receptions;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ReceptionFile : CommonTableTrackingWithId
    {
        public ReceptionFile()
        { }

        public int RE_ReceptionId_FK { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public Reception_FilesType Type { get; set; }
        public virtual ReceptionItem ReceptionItem { get; set; }
    }
}
