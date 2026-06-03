using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ShippingContactVM
    {
        public string receiver { get; set; }
        public string phone { get; set; }
        public AddressVM address { get; set; }
    }
}
