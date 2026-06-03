using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_LineItemVM : LineItemVM
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string brand { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string description { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string sku { get; set; }

    }
}
