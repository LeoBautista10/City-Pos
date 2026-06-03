using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class WarehousePOItem_Historical : CommonTableTracking
    {
        public WarehousePOItem_Historical()
        {
        }
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; } 
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal ExchangeRate { get; set; }
        public int? PurchaseOrderId_FK { get; set; }
        public int? Cat_ArticleId_FK { get; set; } 
        public int? PurchaseOrderItemId_FK { get; set; }
        public int? PPInvoiceId_FK { get; set; }

        public virtual PPInvoice PPInvoice { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Article Article { get; set; }
        public virtual PurchaseOrderItem PurchaseOrderItem { get; set; }
    }
}
