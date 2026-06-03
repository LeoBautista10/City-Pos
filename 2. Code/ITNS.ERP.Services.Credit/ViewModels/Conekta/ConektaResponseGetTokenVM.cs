using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaResponseGetTokenVM
    {
        public string id { get; set; }
        public bool used { get; set; }
        public ConektaReponseGetTokenCheckout checkout { get; set; }
    }
    public class ConektaReponseGetTokenCheckout
    {
        public string id { get; set; }
        public string name { get; set; }
        public int starts_at { get; set; }
        public int expires_at { get; set; }
    }
}
