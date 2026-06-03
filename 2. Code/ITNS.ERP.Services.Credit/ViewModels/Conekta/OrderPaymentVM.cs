using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class OrderPaymentVM
    {
        public List<LineItemVM> line_items { get; set; }
        public string currency { get; set; }
        public CustomInfoVM customer_info { get; set; }
        public MetadataVM metadata { get; set; }
        public List<ChargeVM> charges { get; set; }
        public List<ShippingLineVM> shipping_lines { get; set; }
        public ShippingContactVM shipping_contact { get; set; }
    }
}
