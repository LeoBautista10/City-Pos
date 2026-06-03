using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.Massive_Operations.Queries
{
    public class HeyBankGetMassiveOperationsVM
    {
        public List<HeyBankGetMassiveOperationsDetailVM> detail { get; set; }

    }
    public class HeyBankGetMassiveOperationsDetailVM
    {
        public int recordId { get; set; }
        public string status { get; set; }
        public string statusDetail { get; set; }
        public string transactionId { get; set; }
    }
}
