using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PurchaseStatus
    {
        public PurchaseStatus()
        {
            this.Requisition = new HashSet<Requisition>();
            this.Quotation = new HashSet<Quotation>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.PurchaseOrderExternal = new HashSet<PurchaseOrderExternal>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Group { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual ICollection<Requisition> Requisition { get; set; }
        public virtual ICollection<Quotation> Quotation { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<PurchaseOrderExternal> PurchaseOrderExternal { get; set; }
    }
}