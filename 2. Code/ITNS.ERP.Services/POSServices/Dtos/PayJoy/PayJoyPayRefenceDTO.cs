using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.PayJoy
{
  public  class PayJoyPayRefenceDTO
    {
        public string transactionId { get; set; }
        public int transactionCreatedAt { get; set; }
        public string deviceTag { get; set; }
        public decimal amount { get; set; }
        public string currency { get; set; }
        public string customerName { get; set; }
        public string phoneNumber { get; set; }
    }
}
