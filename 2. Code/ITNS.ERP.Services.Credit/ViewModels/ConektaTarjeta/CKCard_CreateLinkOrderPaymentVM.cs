using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_CreateLinkOrderPaymentVM
    {
        public string name { get; set; }
        public string type { get; set; }
        public bool recurrent { get; set; }
        public long expired_at { get; set; }
        public List<string> allowed_payment_methods { get; set; }
        public bool needs_shipping_contact { get; set; }
        public CKCard_OrderTemplateVM order_template { get; set; }

        public class CKCard_OrderTemplateVM
        {

            public List<LineItemVM> line_items { get; set; }
            public string currency { get; set; }
            public CustomInfoVM customer_info { get; set; }
        }
    }
}
