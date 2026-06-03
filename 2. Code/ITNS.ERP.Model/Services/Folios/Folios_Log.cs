using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios_Log : CommonTableTrackingWithId
    {
        public Folios_Log()
        {
            this.Folios_Log_Breathalyser = new HashSet<Folios_Log_Breathalyser>();
        }

        public int FolioId_FK { get; set; }
        public int SubStatusFolioId_FK { get; set; }
        public string Comment { get; set; }
        public decimal? AverageTime { get; set; }

        public virtual Folios Folios { get; set; }
        public virtual FoliosSubStatus FoliosSubStatus { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Folios_Log_Breathalyser> Folios_Log_Breathalyser { get; set; }
    }
}
