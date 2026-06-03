using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.HeyBankConfig
{
    public class HeyBankConfigVM
    {
        public string B_Application { get; set; }
        public string B_Transaction { get; set; }
        public string Cookie { get; set; }
        public string PathServer_PublicKey_JWE { get; set; }
        public X509Certificate2 Certificate2 { get; set; }
    }

}
