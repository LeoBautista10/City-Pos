using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SA_POSHitBalanceItems : CommonTableTrackingWithId
    {
        public SA_POSHitBalanceItems() { }
        public int SA_POSHitBalanceId_FK { get; set; }
        public string Code { get; set; } // numero o referencia
        public string Folio_Authorization { get; set; }
        public DateTime TransactionTime { get; set; }
        public decimal Amount { get; set; }
        public string Sku { get; set; }
        public BalanceItemStatus Status { get; set; }
        public int? SA_POSId_FK { get; set; }
        public int? SA_POSItemId_FK { get; set; }
        public virtual SA_POSHitBalance SA_POSHitBalance { get; set; }
        public virtual SA_POS SA_POS { get; set; }
        public virtual SA_POSItems SA_POSItems { get; set; }
    }
}
