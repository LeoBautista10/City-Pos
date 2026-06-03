using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_CreateOrderPaymentVM
    {
        public bool pre_authorize { get; set; }
        public string currency { get; set; }
        public MetadataVM metadata { get; set; }
        public CKCard_CheckoutVM checkout { get; set; }
        public CustomInfoVM customer_info { get; set; }
        public List<CKCard_LineItemVM> line_items { get; set; }

    }
    public class CKCard_CreateOrderPayment2VM
    {
        public string currency { get; set; }
        public CustomInfoVM customer_info { get; set; }
        public List<CKCard_LineItemVM> line_items { get; set; }

        public List<ChargeVM> charges { get; set; }
    }
}
