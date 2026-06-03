using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Process_Machines : CommonTableTracking
    {
        public ANP_Process_Machines() { }
        public int ANP_ProcessId_FK { get; set; }
        public int MachineId_FK { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int? Order { get; set; }
        public decimal? Hours { get; set; }
        
        public virtual ANP_Process ANP_Process { get; set; }
        public virtual Machine Machine { get; set; }
    }
}
