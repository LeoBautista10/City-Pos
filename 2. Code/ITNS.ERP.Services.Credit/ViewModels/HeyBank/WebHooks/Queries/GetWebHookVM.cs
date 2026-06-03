using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Queries
{
    public class GetWebHookVM
    {
        public int id { get; set; }
        public string authenticationType { get; set; }
        public string authenticationUrl { get; set; }
        public string notificationUrl { get; set; }
        public string authorizationUrl { get; set; }
        public List<GetWebHookEventVM> events { get; set; }
    }

}
