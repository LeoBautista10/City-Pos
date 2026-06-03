using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ResponseOrderPaymentVM
    {
        public bool Livemode { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string Payment_Status { get; set; }
        public int amount_refunded { get; set; }
        public string Object { get; set; }
        public string Id { get; set; }
        public Metadata Metadata { get; set; }
        public bool is_refundable { get; set; }
        public int created_at { get; set; }
        public int updated_at { get; set; }
        public ShippingLines shipping_lines { get; set; }
        public Charges Charges { get; set; }
    }

    public class Metadata
    {
        public string datos_extra { get; set; }
    }

    public class ShippingLines
    {
        public List<ShippingLine> Data { get; set; }
    }

    public class ShippingLine
    {
        public string Carrier { get; set; }
    }

    public class Charges
    {
        public List<Charge> Data { get; set; }
    }

    public class Charge
    {
        public string Id { get; set; }
        public bool Livemode { get; set; }
        public int created_at { get; set; }
        public string Currency { get; set; }
        public PaymentMethod payment_method { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int Amount { get; set; }
        public int Fee { get; set; }
        public string customer_id { get; set; }
        public string order_id { get; set; }
    }

    public class PaymentMethod
    {
        public string service_name { get; set; }
        public string barcode_url { get; set; }
        public string Type { get; set; }
        public int expires_at { get; set; }
        public string store_name { get; set; }
        public string Reference { get; set; }
    }
}
