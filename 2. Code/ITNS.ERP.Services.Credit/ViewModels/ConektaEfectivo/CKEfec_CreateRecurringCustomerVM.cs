using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo
{
    public class CKEfec_CreateRecurringCustomerVM : CustomInfoVM
    {
        public List<CKEfecRecurringCustomerPaymentSourceVM> payment_sources { get; set; }
        public string custom_reference { get; set; }

    }
    public class CKEfecRecurringCustomerPaymentSourceVM
    {
        public string type { get; set; }
        public long expires_at { get; set; }
    }
}
