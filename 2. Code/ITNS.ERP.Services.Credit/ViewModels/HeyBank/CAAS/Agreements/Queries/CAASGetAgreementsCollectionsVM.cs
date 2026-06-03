using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Queries
{
    public class CAASGetAgreementsCollectionsVM
    {
        public int collectionId { get; set; }
        public int userId { get; set; }
        public string accountNumber { get; set; }
        public string reference { get; set; }
        public double amount { get; set; }
        public string periodicityId { get; set; }
        public object firstCollectionDate { get; set; }
        public CAASGetAgreementsCollectionValidityVM collectionValidity { get; set; }
    }
    public class CAASGetAgreementsCollectionValidityVM
    {
        public string type { get; set; }
        public DateTime validUntil { get; set; }
    }
}
