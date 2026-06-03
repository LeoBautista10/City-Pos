using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.Authentication
{
    public class HeyBankAuthenticationVM
    {
        [JsonProperty("authentication-code")]
        public string authenticationcode { get; set; }
    }
}
