using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SafeUEM
{
    public class MessageVM
    {
        public string[] ids { get; set; }
        public string param { get; set; }
    }

    public class RequestMessageVM
    {
        public string imei { get; set; }
        public string param { get; set; }
    }
}
