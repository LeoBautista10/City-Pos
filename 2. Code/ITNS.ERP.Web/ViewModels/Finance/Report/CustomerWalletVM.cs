using System;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class CustomerWalletVM
    {
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? CreditUsed { get; set; }
        public string Seller { get; set; }
        public string Currency { get; set; }
        public string WayToPay { get; set; }

        public CustomerWalletVM(Customer c)
        {
            this.CustomerId = c.Id;
            this.Customer = string.Format("{0} | {1}", c.Code, c.Name);
            if (c.CreditLimit)
            {
                this.CreditLimit = c.CreditLimitValue;
                this.CreditUsed = c.CreditUsed;
            }
            else
            {
                this.CreditLimit = 0;
                this.CreditUsed = 0;
            }
            this.Seller = c.User.FullName;
            this.Currency = string.Format("{0} | {1}", c.Currency.Code, c.Currency.Name);
            this.WayToPay = c.SAT_WayToPay.Name;
        }

        public CustomerWalletVM() { }
    }
}