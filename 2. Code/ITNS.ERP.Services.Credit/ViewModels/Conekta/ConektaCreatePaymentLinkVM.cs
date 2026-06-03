using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaCreatePaymentLinkVM
    {
        public string name { get; set; }
        public string type { get; set; }
        public bool recurrent { get; set; }
        public int payments_limit_count { get; set; }
        public bool on_demand_enabled { get; set; }
        public bool monthly_installments_enabled { get; set; }
        public List<int> monthly_installments_options { get; set; }
        public long expires_at { get; set; }
        public List<string> allowed_payment_methods { get; set; }
        public bool needs_shipping_contact { get; set; }
        public ConektaLinkOrderTemplateVM order_template { get; set; }
    }
    public class ConektaLinkCustomerInfoVM
    {
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
    }

    public class ConketaLinkLineItemVM
    {
        public string name { get; set; }
        public int unit_price { get; set; }
        public int quantity { get; set; }
    }
    public class ConketaLinkMetadata
    {
        public string CreditoId { get; set; }
    }
    public class ConektaLinkOrderTemplateVM
    {
        public List<ConketaLinkLineItemVM> line_items { get; set; }
        public string currency { get; set; }
        public ConektaLinkCustomerInfoVM customer_info { get; set; }
        public ConketaLinkMetadata metadata { get; set; }
    }
}
