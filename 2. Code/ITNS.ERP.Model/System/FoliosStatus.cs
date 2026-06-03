using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class FoliosStatus : CommonTableTrackingWithId
    {
        public FoliosStatus()
        {
            this.Folios = new HashSet<Folios>();
            this.Folios_SubEstatus = new HashSet<FoliosSubStatus>();
            
        }
        public string Name { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<FoliosSubStatus> Folios_SubEstatus { get; set; }
        
    }
}