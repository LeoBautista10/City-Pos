using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SA_POSHitBalance : CommonTableTrackingWithId
    {
        public SA_POSHitBalance()
        {
            this.SA_POSHitBalanceItems = new HashSet<SA_POSHitBalanceItems>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public DateTime TrasanccionDate { get; set; }
        public BalanceStatus Status { get; set; }
        public decimal PurchaseAmount { get; set; }
        public int QuantityItems { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<SA_POSHitBalanceItems> SA_POSHitBalanceItems { get; set; }
    }
}
