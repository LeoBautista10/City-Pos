using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class BankTranDetailVM
    {
        public BankTranDetailVM()
        {
            CXC = new List<CXCVM>();
            CXP = new List<CXPVM>();
        }

        public List<CXCVM> CXC { get; set; }
        public List<CXPVM> CXP { get; set; }
        public SyncPOLVM Pol { get; set; }
        public BankTransactionVM BT  { get; set; }
    }
}