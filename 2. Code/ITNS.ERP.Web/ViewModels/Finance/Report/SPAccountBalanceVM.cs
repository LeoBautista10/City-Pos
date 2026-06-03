using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Finance.Report
{
    public class SPAccountBalanceVM
    {
        public decimal? Balance { get; set; }
        public string Description { get; set; }
        public string Account { get; set; }
        public string ResponsibleUser { get; set; }

        public SPAccountBalanceVM(SPAccountBalance sp)
        {
            this.Balance = sp.Balance;
            this.Description = sp.Description;
            this.Account = sp.Account;
            this.ResponsibleUser = sp.ResponsibleUser;
        }

        public SPAccountBalanceVM() { }
    }
}