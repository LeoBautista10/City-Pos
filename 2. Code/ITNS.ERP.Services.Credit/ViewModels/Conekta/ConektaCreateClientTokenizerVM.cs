using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaCreateClientTokenizerVM :CustomInfoVM
    {
        public List<ConektaClientTokenPaymentSourcesVM> payment_sources { get; set; }
    }
    public class ConektaClientTokenPaymentSourcesVM
    {
        public string type { get; set; }
        public string token_id { get; set; }

    }
}
