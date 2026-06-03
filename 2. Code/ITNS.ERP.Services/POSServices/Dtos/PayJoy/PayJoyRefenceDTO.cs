using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.Dtos.PayJoy
{
   public class PayJoyRefenceDTO
    {
            public string paymentReference { get; set; }
            public int paymentReferenceExpiration { get; set; }
            public decimal amount { get; set; }
            public string currency { get; set; }
    }
}
