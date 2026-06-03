using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.SafeUEM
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