using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Accounts.Queries
{
    public class TAASGetClabeVM
    {
        public string accountId { get; set; }
        public string clabe { get; set; }
        public string statusId { get; set; }
        public object creationDateTime { get; set; }
        public string clientUserId { get; set; }
        public int taxActivityId { get; set; }
        public string name { get; set; }
        public string lastName { get; set; }
        public string secondLastName { get; set; }
        public string businessName { get; set; }
        public string rfc { get; set; }
        public string email { get; set; }
        public string alias { get; set; }
    }
}
