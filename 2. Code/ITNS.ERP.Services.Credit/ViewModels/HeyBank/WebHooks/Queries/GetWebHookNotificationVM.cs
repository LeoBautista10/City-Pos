using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Queries
{
    public class GetWebHookNotificationVM
    {
        public string id { get; set; }
        public string status { get; set; }
        public string registerDate { get; set; }
        public string notificationDate { get; set; }
        public int retries { get; set; }
        public string lastRetryDate { get; set; }
        public string httpStatusCode { get; set; }
    }
}
