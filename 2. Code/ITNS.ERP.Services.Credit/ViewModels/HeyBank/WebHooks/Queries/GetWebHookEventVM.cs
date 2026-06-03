using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Queries
{
    public class GetWebHookEventVM
    {
        public int id { get; set; }
        public int productId { get; set; }
        public string eventType { get; set; }
        public string description { get; set; }
        public bool authorize { get; set; }
    }
}
