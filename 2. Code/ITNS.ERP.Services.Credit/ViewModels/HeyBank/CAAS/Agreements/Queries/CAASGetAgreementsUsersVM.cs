using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.CAAS.Agreements.Queries
{
    public class CAASGetAgreementsUsersVM
    {
        public int userId { get; set; }
        public string fullName { get; set; }
        public string alias { get; set; }
        public string rfc { get; set; }
        public string financialEntityId { get; set; }
        public string accountNumber { get; set; }
        public string accountType { get; set; }
        public string email { get; set; }
        public int minimumAmount { get; set; }
        public double maximumAmount { get; set; }
    }
}
