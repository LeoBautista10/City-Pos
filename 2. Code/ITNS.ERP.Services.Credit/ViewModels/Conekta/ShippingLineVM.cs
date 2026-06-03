using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ShippingLineVM
    {
        public int amount { get; set; }
        public string carrier { get; set; }
        public string method { get; set; }
        public string tracking_number { get; set; }
    }
}
