using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Requisition_ManualArticle : CommonTableTrackingWithId
    {
        public Requisition_ManualArticle()
        {
            this.RequisitionItem = new HashSet<RequisitionItem>();
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
        }


        public string Name { get; set; }
        public int Cat_UnitOfMeasureId_FK { get; set; }


        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
    }
}