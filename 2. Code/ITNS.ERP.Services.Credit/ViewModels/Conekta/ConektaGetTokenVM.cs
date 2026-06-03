using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaGetTokenVM
    {
        public ConektaGetTokenCheckoutVM card { get; set; }
    }
    public class ConektaGetTokenCheckoutVM
    {
        public string cvc { get; set; }
        public string exp_month { get; set; }
        public string exp_year { get; set; }
        public string name { get; set; }
        public string number { get; set; }
    }
}
