using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS.PayJoyBalance
{
    public class PayJoyBalanceFiltersVM
    {
        public int? BranchTypeId { get; set; }
        public int? BranchId { get; set; }
        public List<PayJoyBalanceItemStatus> Status { get; set; }
        public List<string> TransactionType { get; set; }

        public PayJoyBalanceFiltersVM() { }
    }
}