using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaCreateOrderPaymentCard
    {
        public int amount { get; set; }
        public string currency { get; set; }
        public int amount_refunded { get; set; }
        public ConektaPaymentCardCustomerInfoVM customer_info { get; set; }
        public List<ConektaPaymentCardShippingLineVM> shipping_lines { get; set; }
        public ConektaPaymentCardShippingContactVM shipping_contact { get; set; }
        public ConektaPaymentCardMetadataVM metadata { get; set; }
        public List<ConektaPaymentCardLineItemVM> line_items { get; set; }
        public List<ConektaPaymentCardChargeVM> charges { get; set; }
        public List<ConektaPaymentCardDiscountLineVM> discount_lines { get; set; }
        public List<ConektaPaymentCardTaxLine> tax_lines { get; set; }
    }
    public class ConektaPaymentCardShippingLineVM: ShippingLineVM
    {
        public string @object { get; set; }

    }
    public class ConektaPaymentCardCustomerInfoVM
    {
        public string customer_id { get; set; }
    }
    public class ConektaPaymentCardShippingContactVM :ShippingContactVM
    {
        public string between_streets { get; set; }

        public ConektaPaymentCardShippingContactVM()
        {
            address = new ConektaPaymentCardAddressVM();
        }
    }
    public class ConektaPaymentCardAddressVM : AddressVM
    {
        public bool residential { get; set; }
        public string @object { get; set; }
    }
    public class ConektaPaymentCardMetadataVM
    {
        public string Integration { get; set; }
        public string Integration_Type { get; set; }
        public string Valor3 { get; set; }
        public string IEPS { get; set; }
    }
    public class ConektaPaymentCardLineItemVM : LineItemVM
    {
        public string description { get; set; }
        public string sku { get; set; }
        public List<string> tags { get; set; }
        public string brand { get; set; }
        public ConektaPaymentCardMetadataVM metadata { get; set; }
    }

    public class ConektaPaymentCardChargeVM 
    {
        public ConektaPaymentCardPaymentMethodVM payment_method { get; set; }
    }
    public class ConektaPaymentCardPaymentMethodVM
    {
        public string type { get; set; }

    }
    public class ConektaPaymentCardDiscountLineVM
    {
        public string code { get; set; }
        public int amount { get; set; }
        public string type { get; set; }
    }
    public class ConektaPaymentCardTaxLine
    {
        public string description { get; set; }
        public int amount { get; set; }
        public ConektaPaymentCardMetadataVM metadata { get; set; }
    }
}
