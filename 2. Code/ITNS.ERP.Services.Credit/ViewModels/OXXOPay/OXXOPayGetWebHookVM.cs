using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class OXXOPayGetWebHookVM
    {
        public List<OXXOPayGetWebHookDatumVM> data { get; set; }

    }
    public class OXXOPayGetWebHookDatumVM
    {
        public string url { get; set; }
        public string status { get; set; }
        public List<string> subscribed_events { get; set; }
        public bool synchronous { get; set; }
        public string id { get; set; }
        public string @object { get; set; }
        public bool production_enabled { get; set; }
        public bool development_enabled { get; set; }
    }
}
