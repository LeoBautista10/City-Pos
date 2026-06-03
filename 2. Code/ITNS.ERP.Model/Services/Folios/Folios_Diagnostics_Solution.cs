using System;
using System.Collections.Generic;


namespace ITNS.ERP.Model
{
    public class Folios_Diagnostics_Solution : CommonTableTrackingWithId
    {
        public Folios_Diagnostics_Solution() { }
        public int FolioId_FK { get; set; }
        public DateTime Date { get; set; }
        public int UserId_Fk { get; set; }
        public string Diagnostic { get; set; }
        public virtual Folios Folios { get; set; }
        public virtual User User { get; set; }
    }
}
