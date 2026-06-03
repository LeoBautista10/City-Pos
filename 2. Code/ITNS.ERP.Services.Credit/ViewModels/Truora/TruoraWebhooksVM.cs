using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{

    public class TruoraWebhookResponseVM
    {
        public string iss { get; set; }
        public int iat { get; set; }
        public List<TruoraWebhookEventApiVM> events { get; set; }
    }

    public class TruoraWebhookEventApiVM
    {
        public string id { get; set; }
        public string event_type { get; set; }
        public string event_action { get; set; }
        [JsonProperty("object")]
        public TruoraWebhookEventObjectDataApiVM data_object { get; set; }
        public string version { get; set; }
        public DateTime timestamp { get; set; }
    }

    public class TruoraWebhookEventObjectDataApiVM
    {
        public string process_id { get; set; }
        public string status { get; set; }
    }

}
