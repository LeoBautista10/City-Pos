using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DATR.Consents.Queries
{
    public class DATRGetConsentsVM
    {
        public string ConsentId { get; set; }
        public string AccountNumber { get; set; }          
        public string CreditCardNumber { get; set; }       
        public object CreationDateTime { get; set; }
        public string Status { get; set; }
        public object ExpirationDateTime { get; set; }
        public object TransactionFromDateTime { get; set; }
        public object TransactionToDateTime { get; set; }
    }
}
