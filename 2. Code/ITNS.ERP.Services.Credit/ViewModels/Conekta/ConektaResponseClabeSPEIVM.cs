using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaResponseClabeSPEIVM
    {
        public string id { get; set; }
        public bool livemode { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public string payment_status { get; set; }
        public int created_at { get; set; }
        public ConektaSPEIChargesVM charges { get; set; }
    }
    public class ConektaSPEIChargesVM
    {
        public List<ConektaSPEIDataVM> data { get; set; }
    }
    public class ConektaSPEIDataVM
    {
        public ConektaSPEIPaymentMethodVM payment_method { get; set; }
        public string order_id { get; set; }
        public long amount { get; set; }

    }
    public class ConektaSPEIPaymentMethodVM
    {
        public string clabe { get; set; }
        public string bank { get; set; }
        public string receiving_account_number { get; set; }
        public string receiving_account_bank { get; set; }
        public string @object { get; set; }
        public string type { get; set; }
        public int expires_at { get; set; }
    }
}
