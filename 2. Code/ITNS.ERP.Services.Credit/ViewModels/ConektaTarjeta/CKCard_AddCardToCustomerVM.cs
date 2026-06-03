using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_AddCardToCustomerVM : CustomInfoVM
    {
        public List<PaymentSourceVM> payment_sources { get; set; }

    }
}
