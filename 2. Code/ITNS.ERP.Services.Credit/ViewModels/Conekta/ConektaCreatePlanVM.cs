using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaCreatePlanVM
    {
        public string id { get; set; }
        public string name { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public string interval { get; set; }
        public int frequency { get; set; }
        public int trial_period_days { get; set; }
        public int expiry_count { get; set; }
    }
}
