using System;
using System.Collections.Generic;


namespace ITNS.ERP.Model
{
    public class FoliosSubStatus : CommonTableTrackingWithId
    {
        public FoliosSubStatus() 
        {
            this.Folios = new HashSet<Folios>();
        }
        public string Name { get; set; }
        public int FoliosEstatusId_FK { get; set; }
        public string TypeChange { get; set; }
        public virtual FoliosStatus FoliosEstatus { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
        public ICollection<Folios_Log> Folios_Log { get; set; }
    }
}
