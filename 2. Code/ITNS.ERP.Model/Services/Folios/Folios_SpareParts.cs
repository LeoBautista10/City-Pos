using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios_SpareParts : CommonTableTrackingWithId
    {
        public Folios_SpareParts() { }

        public int FolioId_Fk { get; set; }
        public int SaleOrderId_FK { get; set; }
        public virtual Folios Folios { get; set; }
        public virtual Sale Sale { get; set; }
        public virtual User User { get; set; }

    }
}
