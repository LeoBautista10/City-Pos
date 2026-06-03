using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MoonFlow
{
    public class ManagePaymentOrderRecordsB2CMassive
    {
        public bool sendEmail { get; set; }
        public List<ManagePaymentOrderRecordsB2CMassiveDatumVM> data { get; set; }
    }
    public class ManagePaymentOrderRecordsB2CMassiveDatumVM
    {
        public int documentTypeId { get; set; }
        public string documentNumber { get; set; }
        public string paymentCode { get; set; }
        public string currency { get; set; }
        public int amount { get; set; }
        public string dueDate { get; set; }
        public object productName { get; set; }
        //public int feesAndPenalties { get; set; }
        public int discount { get; set; }
        public string externalClientId { get; set; }
        public int quota { get; set; }
        public string issuedDate { get; set; }
        //public string description { get; set; }//
        public bool deleted { get; set; }
        public object externalOrderId { get; set; }
    }

}
