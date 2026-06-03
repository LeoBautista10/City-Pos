using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class PaymentMethodVM
    {
        public string type { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long expires_at { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string token_id { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? monthly_installments { get; set; }

    }
}
