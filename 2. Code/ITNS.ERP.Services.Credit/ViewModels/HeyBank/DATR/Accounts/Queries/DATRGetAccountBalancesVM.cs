using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Accounts.Queries
{
    public class DATRGetAccountBalancesVM
    {
        public string AccountIndicator { get; set; }
        public decimal Balance { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal RetainedBalance { get; set; }
        public string Currency { get; set; }
    }
}
