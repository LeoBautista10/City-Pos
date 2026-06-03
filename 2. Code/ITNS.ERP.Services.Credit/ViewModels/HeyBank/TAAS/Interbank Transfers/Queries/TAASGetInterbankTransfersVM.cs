using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.TAAS.Interbank_Transfers.Queries
{
    public class TAASGetInterbankTransfersVM
    {
        public string transferId { get; set; }
        public string issuerAccountNumber { get; set; }
        public string issuerFullName { get; set; }
        public TAASInterbankTransfersRecipientVM recipient { get; set; }
        public DateTime registrationDateTime { get; set; }
        public DateTime appliedDateTime { get; set; }
        public string operationNumber { get; set; }
        public string trackingNumber { get; set; }
        public string operationTypeId { get; set; }
        public string type { get; set; }
        public double amount { get; set; }
        public string status { get; set; }
        public string concept { get; set; }
    }
    public class TAASInterbankTransfersRecipientVM
    {
        public string accountId { get; set; }
        public string accountNumber { get; set; }
        public string fullName { get; set; }
        public string rfc { get; set; }
        public string curp { get; set; }
    }
}
