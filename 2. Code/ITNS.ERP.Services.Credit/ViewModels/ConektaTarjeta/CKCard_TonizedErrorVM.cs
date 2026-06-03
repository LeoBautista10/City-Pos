using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_TonizedErrorVM
    {
        public List<CKCard_TonizedErrorDetailVM> details { get; set; }
        public class CKCard_TonizedErrorDetailVM
        {
            public string code { get; set; }
        }
    }

}
