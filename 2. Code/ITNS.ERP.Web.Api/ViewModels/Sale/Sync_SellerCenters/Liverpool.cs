using ITNS.ERP.Services;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Liverpool : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }

        public Liverpool(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey);
            this.PublicKey = PublicKey;
        }
        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            try
            {
                string parameters = "";
                parameters += "?";
                parameters += "order_state_codes=";
                parameters += "SHIPPING";


                var client = new RestClient(this.Url + "/api/orders"+parameters)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", this.PrivateKey);
                
                IRestResponse response = client.Execute(request);

                LiverpoolData.LiverpoolOrders liverpoolData = Newtonsoft.Json.JsonConvert.DeserializeObject<LiverpoolData.LiverpoolOrders>(response.Content);

                if (liverpoolData != null && liverpoolData.total_count > 0 && liverpoolData.orders != null)
                {
                    foreach (var order in liverpoolData.orders)
                    {
                        SaleFullIFields saleVM = new SaleFullIFields
                        {
                            PurchaseOrderCustomer = order.order_id,
                            RequiredDate =  order.shipping_deadline//order.acceptance_decision_date.AddDays(order.leadtime_to_ship)
                        };

                        List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                        foreach (var orderItem in order.order_lines)
                        {
                            lst_items.Add(new SaleItemFullFields() { 
                            ArticleSKU= orderItem.product_sku,
                            Amount=orderItem.quantity,
                            UnitPrice=decimal.Parse( orderItem.price_unit.ToString()),
                            Description=orderItem.order_line_id,
                            RequiredDate= order.shipping_deadline
                            });
                        }

                        if (lst_items.Count() == 0)
                            continue;

                        if (order.customer.billing_address != null)
                        {
                            saleVM.Sale_Invoice_To.City = order.customer.billing_address.city;
                            saleVM.Sale_Invoice_To.Country = order.customer.billing_address.country;
                            saleVM.Sale_Invoice_To.LegalName = order.customer.billing_address.firstname;
                            saleVM.Sale_Invoice_To.LastName = order.customer.billing_address.lastname;
                            saleVM.Sale_Invoice_To.State = order.customer.billing_address.state;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.billing_address.street_1;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.billing_address.street_2;
                            saleVM.Sale_Invoice_To.Phone = order.customer.billing_address.phone;
                            
                        }

                        if (order.customer.shipping_address != null)
                        {
                            saleVM.Sale_Ship_ToVM.City = order.customer.shipping_address.city;
                            saleVM.Sale_Invoice_To.Country = order.customer.shipping_address.country;
                            
                            saleVM.Sale_Ship_ToVM.Name = order.customer.shipping_address.firstname;
                            saleVM.Sale_Ship_ToVM.Name = order.customer.shipping_address.lastname;
                            saleVM.Sale_Ship_ToVM.PhoneNumber = order.customer.shipping_address.phone;
                            saleVM.Sale_Ship_ToVM.State = order.customer.shipping_address.state;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.shipping_address.street_1;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.shipping_address.street_2;
                        }
                        saleVM.ItemsFull = lst_items;
                        Orders.Add(saleVM);
                    }
                }
            }
            catch (Exception )
            {
               
            }
           
            return Orders;
        }

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            try
            {
                string parameters = "";
                parameters += "?";
                parameters += "order_state_codes=";
                parameters += "SHIPPING";


                var client = new RestClient(this.Url + "/api/orders" + parameters)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", this.PrivateKey);

                IRestResponse response = client.Execute(request);

                LiverpoolData.LiverpoolOrders liverpoolData = Newtonsoft.Json.JsonConvert.DeserializeObject<LiverpoolData.LiverpoolOrders>(response.Content);

                if (liverpoolData != null && liverpoolData.total_count > 0 && liverpoolData.orders != null)
                {
                    foreach (var order in liverpoolData.orders)
                    {
                        SaleFullIFields saleVM = new SaleFullIFields
                        {
                            PurchaseOrderCustomer = order.order_id,
                            RequiredDate = order.shipping_deadline
                        };

                        List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                        foreach (var orderItem in order.order_lines)
                        {
                            lst_items.Add(new SaleItemFullFields()
                            {
                                ArticleSKU = orderItem.product_sku,
                                Amount = orderItem.quantity,
                                UnitPrice = decimal.Parse(orderItem.price_unit.ToString()),
                                Description = orderItem.order_line_id,
                                RequiredDate = order.shipping_deadline
                            });
                        }

                        if (lst_items.Count() == 0)
                            continue;

                        if (order.customer.billing_address != null)
                        {
                            saleVM.Sale_Invoice_To.City = order.customer.billing_address.city;
                            saleVM.Sale_Invoice_To.Country = order.customer.billing_address.country;
                            saleVM.Sale_Invoice_To.LegalName = order.customer.billing_address.firstname;
                            saleVM.Sale_Invoice_To.LastName = order.customer.billing_address.lastname;
                            saleVM.Sale_Invoice_To.State = order.customer.billing_address.state;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.billing_address.street_1;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.billing_address.street_2;
                            saleVM.Sale_Invoice_To.Phone = order.customer.billing_address.phone;
                            
                        }

                        if (order.customer.shipping_address != null)
                        {
                            saleVM.Sale_Ship_ToVM.City = order.customer.shipping_address.city;
                            saleVM.Sale_Invoice_To.Country = order.customer.shipping_address.country;
                            saleVM.Sale_Ship_ToVM.Name = order.customer.shipping_address.firstname;
                            saleVM.Sale_Ship_ToVM.Name = order.customer.shipping_address.lastname;
                            saleVM.Sale_Ship_ToVM.PhoneNumber = order.customer.shipping_address.phone;
                            saleVM.Sale_Ship_ToVM.State = order.customer.shipping_address.state;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.shipping_address.street_1;
                            saleVM.Sale_Ship_ToVM.Street = order.customer.shipping_address.street_2;
                           
                        }                    
                        saleVM.ItemsFull = lst_items;
                        
                        Orders.Add(saleVM);
                    }
                }
            }
            catch (Exception )
            {
                
            }    
            return Orders;
        }
       
        #region Private
        private class LiverpoolData
        {
            // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
            public class BillingAddress
            {
                public string city { get; set; }
                public string civility { get; set; }
                public object company { get; set; }
                public string country { get; set; }
                public string country_iso_code { get; set; }
                public string firstname { get; set; }
                public string lastname { get; set; }
                public string state { get; set; }
                public string street_1 { get; set; }
                public string street_2 { get; set; }
                public string zip_code { get; set; }
                public string phone { get; set; }
            }

            public class Center
            {
                public string code { get; set; }
            }

            public class Channel
            {
                public string code { get; set; }
                public string label { get; set; }
            }

            public class CommissionTaxis
            {
                public double amount { get; set; }
                public string code { get; set; }
                public double rate { get; set; }
            }

            public class Customer
            {
                public BillingAddress billing_address { get; set; }
                public object civility { get; set; }
                public string customer_id { get; set; }
                public string firstname { get; set; }
                public string lastname { get; set; }
                public string locale { get; set; }
                public ShippingAddress shipping_address { get; set; }
            }

            public class Fulfillment
            {
                public Center center { get; set; }
            }

            public class Order
            {
                public DateTime acceptance_decision_date { get; set; }
                public bool can_cancel { get; set; }
                public bool can_shop_ship { get; set; }
                public Channel channel { get; set; }
                public string commercial_id { get; set; }
                public DateTime created_date { get; set; }
                public string currency_iso_code { get; set; }
                public Customer customer { get; set; }
                public DateTime customer_debited_date { get; set; }
                public bool customer_directly_pays_seller { get; set; }
                public string customer_notification_email { get; set; }
                public object delivery_date { get; set; }
                public Fulfillment fulfillment { get; set; }
                public bool has_customer_message { get; set; }
                public bool has_incident { get; set; }
                public bool has_invoice { get; set; }
                public DateTime last_updated_date { get; set; }
                public int leadtime_to_ship { get; set; }
                public List<OrderAdditionalField> order_additional_fields { get; set; }
                public string order_id { get; set; }
                public List<OrderLine> order_lines { get; set; }
                public string order_state { get; set; }
                public string order_state_reason_code { get; set; }
                public string order_state_reason_label { get; set; }
                public string order_tax_mode { get; set; }
                public string paymentType { get; set; }
                public string payment_type { get; set; }
                public string payment_workflow { get; set; }
                public double price { get; set; }
                public Promotions promotions { get; set; }
                public object quote_id { get; set; }
                public string shipping_carrier_code { get; set; }
                public string shipping_company { get; set; }
                public DateTime shipping_deadline { get; set; }
                public double shipping_price { get; set; }
                public object shipping_pudo_id { get; set; }
                public string shipping_tracking { get; set; }
                public string shipping_tracking_url { get; set; }
                public string shipping_type_code { get; set; }
                public string shipping_type_label { get; set; }
                public string shipping_zone_code { get; set; }
                public string shipping_zone_label { get; set; }
                public double total_commission { get; set; }
                public double total_price { get; set; }
                public DateTime transaction_date { get; set; }
                public string transaction_number { get; set; }
                
            }

            public class OrderAdditionalField
            {
                public string code { get; set; }
                public string type { get; set; }
                public string value { get; set; }
            }

            public class OrderLine
            {
                public bool can_refund { get; set; }
                public List<object> cancelations { get; set; }
                public string category_code { get; set; }
                public string category_label { get; set; }
                public double commission_fee { get; set; }
                public double commission_rate_vat { get; set; }
                public List<CommissionTaxis> commission_taxes { get; set; }
                public double commission_vat { get; set; }
                public DateTime created_date { get; set; }
                public DateTime debited_date { get; set; }
                public object description { get; set; }
                public DateTime last_updated_date { get; set; }
                public int offer_id { get; set; }
                public string offer_sku { get; set; }
                public string offer_state_code { get; set; }
                public List<OrderLineAdditionalField> order_line_additional_fields { get; set; }
                public string order_line_id { get; set; }
                public int order_line_index { get; set; }
                public string order_line_state { get; set; }
                public object order_line_state_reason_code { get; set; }
                public object order_line_state_reason_label { get; set; }
                public double price { get; set; }
                public object price_additional_info { get; set; }
                public double price_unit { get; set; }
                public List<ProductMedia> product_medias { get; set; }
                public string product_sku { get; set; }
                public string product_title { get; set; }
                public List<object> promotions { get; set; }
                public int quantity { get; set; }
                public DateTime? received_date { get; set; }
                public List<Refund> refunds { get; set; }
                public DateTime? shipped_date { get; set; }
                public double shipping_price { get; set; }
                public object shipping_price_additional_unit { get; set; }
                public object shipping_price_unit { get; set; }
                public List<object> shipping_taxes { get; set; }
                public List<object> taxes { get; set; }
                public double total_commission { get; set; }
                public double total_price { get; set; }
            }

            public class OrderLineAdditionalField
            {
                public string code { get; set; }
                public string type { get; set; }
                public string value { get; set; }
            }

            public class ProductMedia
            {
                public string media_url { get; set; }
                public string mime_type { get; set; }
                public string type { get; set; }
            }

            public class Promotions
            {
                public List<object> applied_promotions { get; set; }
                public int total_deduced_amount { get; set; }
            }

            public class Refund
            {
                public double amount { get; set; }
                public double commission_amount { get; set; }
                public double commission_tax_amount { get; set; }
                public List<CommissionTaxis> commission_taxes { get; set; }
                public double commission_total_amount { get; set; }
                public DateTime created_date { get; set; }
                public string id { get; set; }
                public int quantity { get; set; }
                public string reason_code { get; set; }
                public double shipping_amount { get; set; }
                public List<object> shipping_taxes { get; set; }
                public string state { get; set; }
                public List<object> taxes { get; set; }
            }

            public class LiverpoolOrders
            {
                public List<Order> orders { get; set; }
                public int total_count { get; set; }
            }

            public class ShippingAddress
            {
                public object additional_info { get; set; }
                public string city { get; set; }
                public string civility { get; set; }
                public object company { get; set; }
                public string country { get; set; }
                public string country_iso_code { get; set; }
                public string firstname { get; set; }
                public string lastname { get; set; }
                public string phone { get; set; }
                public string state { get; set; }
                public string street_1 { get; set; }
                public string street_2 { get; set; }
                public string zip_code { get; set; }
            }

        }
        #endregion
    }
}