using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Recipient_Accounts.Queries
{
    public class DAASGetRecipientAccountsVM
    {
        public string recipientAccountId { get; set; }
        public string accountNumber { get; set; }
        public int accountType { get; set; }
        public string financialEntityId { get; set; }
        public string beneficiaryName { get; set; }
        public string alias { get; set; }
        public string beneficiaryRFC { get; set; }
        public string status { get; set; }
        public string email { get; set; }
        public string reasonRejected { get; set; }
    }
}
