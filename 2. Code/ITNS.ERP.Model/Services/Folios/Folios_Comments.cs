using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios_Comments : CommonTableTrackingWithId
    {
        public Folios_Comments() { }
        public int FolioId_FK { get; set; }
        public DateTime Date { get; set; }
        public int UserId_Fk { get; set; }
        public string Comment { get; set; }
        public virtual Folios Folios { get; set; }
        public virtual User User { get; set; }

    }
}
