using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Queries
{
    public class CAASGetAgreementsVM
    {
        public int agreementId { get; set; }
        public int fundConcentrationId { get; set; }
        public string agreementAccountNumber { get; set; }
        public string fundConcentrationName { get; set; }
        public CAASGetAgreementsBailVM bail { get; set; }
    }
    public class CAASGetAgreementsBailVM
    {
        public int availableFunds { get; set; }
        public int monthlyTransactionLimit { get; set; }
        public int frozenBalance { get; set; }
    }
}
