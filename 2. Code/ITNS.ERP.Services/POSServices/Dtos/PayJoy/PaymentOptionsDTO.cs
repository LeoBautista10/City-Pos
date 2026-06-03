using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.PayJoy
{
    public class PaymentOptionsDTO
    {
        public bool flexibleAmountEnabled { get; set; }
        public string deviceTag { get; set; }
        public string currency { get; set; }
        public decimal minimumPaymentAmount { get; set; }
        public decimal fullPayoffAmount { get; set; }
        public string customerName { get; set; }
        public string phoneNumber { get; set; }
        public List<PaymentOption> paymentOptions { get; set; }
    }

    public class PaymentOption
    {
        public int daysPaid { get; set; }
        public decimal amount { get; set; }
    }
}
