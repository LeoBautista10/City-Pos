using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_CheckoutVM
    {
        public List<string> allowed_payment_methods { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public long expires_at { get; set; }

    }
}
