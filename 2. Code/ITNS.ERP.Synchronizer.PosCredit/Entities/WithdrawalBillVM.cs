using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.PosCredit.Entities
{
    public class WithdrawalBillVM
    {
        public WithdrawalBillVM() { }

        public int WithdrawalId { get; set; }

        public decimal CurrencyBillCode { get; set; }
        public int CurrencyBillId { get; set; }
        public decimal Total { get; set; }
        public string Bill { get; set; }
        public decimal MontoTotal { get; set; }
        public WithdrawalBillVM(WithdrawalBill m)
        {
            this.WithdrawalId = m.POS_WithdrawalId_FK;
            this.CurrencyBillId = m.Cat_CurrencyBillId_FK;
            this.Total = m.Total;
            this.Bill = m.CurrencyBill.Name;
            this.CurrencyBillCode = Convert.ToDecimal(m.CurrencyBill.Code);
            this.MontoTotal = this.Total * this.CurrencyBillCode;
        }
    }
}
