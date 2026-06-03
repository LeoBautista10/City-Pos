using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class CustomInfoVM
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string name { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string email { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string phone { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string customer_id { get; set; }
    }
}
