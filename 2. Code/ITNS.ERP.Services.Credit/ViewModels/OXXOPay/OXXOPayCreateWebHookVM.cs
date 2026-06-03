using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class OXXOPayCreateWebHookVM
    {
        public string url { get; set; }
        public bool synchronous { get; set; } = true;
    }
}
