using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank
{
    public class HeyBankTokenResult
    {
        public HeyBankTokenResponseVM Token { get; set; }
        public HeyBankTokenErrorVM Error { get; set; }
        public bool Success => Token != null && Error == null;
    }
}
