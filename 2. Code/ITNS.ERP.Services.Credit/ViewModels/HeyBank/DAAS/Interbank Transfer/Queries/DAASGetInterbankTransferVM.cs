using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Queries
{
    public class DAASGetInterbankTransferVM
    {
        public string issuerAccountNumber { get; set; }
        public List<DAASGetInterbankTransferListVM> transferList { get; set; }

    }
    public class DAASGetInterbankTransferListVM
    {
        public string transferID { get; set; }
        public string issuerFinancialEntityId { get; set; }
        public DAASGetInterbankTransferRecipientVM recipient { get; set; }
        public decimal amount { get; set; }
        public string concept { get; set; }
        public DateTime? registrationDateTime { get; set; }
        public DateTime? appliedDateTime { get; set; }
        public string operationNumber { get; set; }
        public string trackingNumber { get; set; }
        public string status { get; set; }
        public DAASGetInterbankTransferErrorVM error { get; set; }

    }
    public class DAASGetInterbankTransferRecipientVM
    {
        public string accountType { get; set; }
        public string accountNumber { get; set; }
    }
    public class DAASGetInterbankTransferErrorVM
    {
        public string reasonRejection { get; set; }
    }
}