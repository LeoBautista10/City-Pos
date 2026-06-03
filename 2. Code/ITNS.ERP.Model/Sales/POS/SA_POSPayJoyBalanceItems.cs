using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSPayJoyBalanceItems:CommonTableTrackingWithId
    {
        public SA_POSPayJoyBalanceItems() { }

        public int SA_POSPayJoyBalanceId_FK { get; set; }
        public DateTime TransactionTime { get; set; }
        public string MerchantName { get; set; }
        public string Device { get; set; }
        public string TransactionType { get; set; }
        public string DeviceFamily { get; set; }
        public string DeviceModel { get; set; }
        public string Imei { get; set; }
        public string SalesClerkId { get; set; }
        public string SalesClerkName { get; set; }
        public int Months { get; set; }
        public string FinanceProduct { get; set; }
        public decimal OwedByPayJoy { get; set; }
        public decimal OwedByCitycellMX { get; set; }
        public PayJoyBalanceItemStatus Status { get; set; }
        public int? SA_POSId_FK { get; set; }
        public int? SA_POSItemId_FK { get; set; }
        public int? Cat_ItemId_FK { get; set; }

        public int? WHS_BranchOfficeId_FK { get; set; }
        public int? DeviceFoundIn_WHS_BranchId_FK { get; set; }
        public virtual SA_POSPayJoyBalance SA_POSPayJoyBalance { get; set; }
        public virtual SA_POS SA_POS { get; set; }
        public virtual Model.SA_POSItems SA_POSItems { get; set; }
        public virtual Model.Article Article { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual Warehouse DeviceFound_Warehouse { get; set; }

    }
}
