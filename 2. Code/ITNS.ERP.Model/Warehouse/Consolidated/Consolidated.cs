using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Consolidated : CommonTableTrackingWithId
    {
        public Consolidated()
        {
            this.ConsolidatedItem = new HashSet<ConsolidatedItem>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public bool Active { get; set; }


        public virtual Company Company { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Article Article { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<ConsolidatedItem> ConsolidatedItem { get; set; }
    }
}
