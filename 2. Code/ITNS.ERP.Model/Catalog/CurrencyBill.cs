using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CurrencyBill : CommonTableTrackingWithId
    {
        public CurrencyBill() {

            this.WithdrawalBill = new HashSet<WithdrawalBill>();
        }


        public int Cat_CurrencyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public virtual Currency Currency { get; set; }

        public virtual ICollection<WithdrawalBill> WithdrawalBill { get; set; }
    }
}
