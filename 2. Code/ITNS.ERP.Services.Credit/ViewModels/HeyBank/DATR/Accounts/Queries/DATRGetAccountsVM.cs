using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Accounts.Queries
{
    public class DATRGetAccountsVM
    {
        public List<DATRGetAccountVM> Account { get; set; }
    }
    public class DATRAccountDetailsVM
    {
        public string SchemeName { get; set; }
        public string Identification { get; set; }
        public string Name { get; set; }
    }
    public class DATRGetAccountVM
    {
        public string AccountId { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
        public string AccountType { get; set; }
        public string AccountSubType { get; set; }
        public string AccountIndicator { get; set; }
        public string OnboardingType { get; set; }
        public string Nickname { get; set; }
        public object OpeningDate { get; set; }
        public DATRAccountDetailsVM AccountDetails { get; set; }
    }
}
