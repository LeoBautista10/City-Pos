using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Withdrawal : CommonTableTrackingWithId
    {
        public Withdrawal()
        {
            this.WithdrawalBill = new HashSet<WithdrawalBill>();
            this.BoxCutWithdrawal = new HashSet<BoxCutWithdrawal>();
        }

        public int WHS_WarehouseId_FK { get; set; }
        public int Folio { get; set; }  
        public decimal Total { get; set; }

        public virtual Warehouse Warehouse { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<WithdrawalBill> WithdrawalBill { get; set; }
        public virtual ICollection<BoxCutWithdrawal> BoxCutWithdrawal { get; set; }
    }
}