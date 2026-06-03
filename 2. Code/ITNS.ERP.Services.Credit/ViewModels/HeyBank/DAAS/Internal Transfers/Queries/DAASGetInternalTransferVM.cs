using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Internal_Transfers.Queries
{
    public class DAASGetInternalTransferVM
    {
        public string issuerAccountNumber { get; set; }
        public List<DAASGetInternalTransferTransferList> transferList { get; set; }
    }
    public class DAASGetInternalTransferTransferList
    {
        public string accountType { get; set; }
        public string recipientAccountNumber { get; set; }
        public string transferID { get; set; }
        public double amount { get; set; }
        public object appliedDateTime { get; set; }
        public string transferDescription { get; set; }
        public string status { get; set; }
        public DAASGetInternalTransferError error { get; set; }
    }
    public class DAASGetInternalTransferError
    {
        public string reasonRejection { get; set; }
    }
}
