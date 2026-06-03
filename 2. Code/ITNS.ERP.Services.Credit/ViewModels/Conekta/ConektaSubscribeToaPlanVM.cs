using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaSubscribeToaPlanVM
    {
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string plan_id { get; set; }
        public List<ConektaSuscribetoaPlanPaymentSourceVM> payment_sources { get; set; }
    }
    public class ConektaSuscribetoaPlanPaymentSourceVM
    {
        public string type { get; set; }
        public string token_id { get; set; }
    }
}
