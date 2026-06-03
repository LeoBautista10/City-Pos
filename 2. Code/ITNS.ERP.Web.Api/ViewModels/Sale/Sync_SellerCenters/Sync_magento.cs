using ITNS.ERP.Services;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_magento : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }

        public Sync_magento(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey);
            this.PublicKey = PublicKey;
        }

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            string token = GetToken();
            string tokenDes = Newtonsoft.Json.JsonConvert.SerializeObject(token);
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            try

            {
                // Api.Helpers.Utilities.Log("LLego al sync");

                if (string.IsNullOrEmpty(token))
                    return Orders;

                string Parameters = "";
                Parameters += "searchCriteria[filter_groups][0][filters][0][field]=";
                Parameters += "status";
                Parameters += "&";
                Parameters += "searchCriteria[filter_groups][0][filters][0][value]=";
                Parameters += "canceled";
                Parameters += "&";
                Parameters += "searchCriteria[filter_groups][0][filters][0][condition_type]=";
                Parameters += "eq";
                Parameters += "&";
                if (StarDate != null && EndDate != null)
                {
                    Parameters += "searchCriteria[filter_groups][1][filters][0][field]=";
                    Parameters += "created_at";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][1][filters][0][condition_type]=";
                    Parameters += "from";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][1][filters][0][value]=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", StarDate);
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][field]=";
                    Parameters += "created_at";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][condition_type]=";
                    Parameters += "to";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][value]=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", EndDate);

                }

                var client = new RestClient(this.Url + "orders?" + Parameters);

                client.Timeout = -1;

                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", $"Bearer {token}");
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                Orders OrdersRoot = Newtonsoft.Json.JsonConvert.DeserializeObject<Orders>(response.Content);

                if (OrdersRoot == null)
                    return Orders;

                //Api.Helpers.Utilities.Log("Trajo: " + OrdersRoot.total_count);
                foreach (var order in OrdersRoot.items)
                {
                    SaleFullIFields saleVM = new SaleFullIFields
                    {
                        PurchaseOrderCustomer = order.increment_id
                    };

                    List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                    foreach (var orderLine in order.items.Where(a => a.parent_item == null && a.price > 0))
                    {
                        saleVM.RequiredDate = DateTime.Parse(orderLine.created_at);

                        lst_items.Add(new SaleItemFullFields
                        {
                            ArticleSKU = orderLine.sku,
                            Amount = Convert.ToDecimal(orderLine.qty_ordered),
                            UnitPrice = Convert.ToDecimal(orderLine.row_total_incl_tax),
                            Description = orderLine.name,
                            RequiredDate = saleVM.RequiredDate
                        });
                    }
                    if (lst_items.Count() == 0)
                        continue;

                    if (order.billing_address != null)
                    {
                        saleVM.Sale_Invoice_To.City = order.billing_address.city;
                        saleVM.Sale_Invoice_To.Country = order.billing_address.country_id;
                        saleVM.Sale_Invoice_To.LegalName = order.billing_address.firstname;
                        saleVM.Sale_Invoice_To.LastName = order.billing_address.lastname;
                        saleVM.Sale_Invoice_To.Phone = order.billing_address.telephone;

                    }
                    if (order.extension_attributes != null)
                    {
                        foreach (var listDirection in order.extension_attributes.shipping_assignments)
                        {
                            saleVM.Sale_Ship_ToVM.City = listDirection.shipping.address.city;
                            saleVM.Sale_Ship_ToVM.State = listDirection.shipping.address.region;
                            saleVM.Sale_Ship_ToVM.Name = string.Format("{0} {1}", listDirection.shipping.address.firstname, listDirection.shipping.address.lastname);
                            saleVM.Sale_Ship_ToVM.PostalCode = listDirection.shipping.address.postcode;
                            saleVM.Sale_Ship_ToVM.ReferenceStreet = listDirection.shipping.address.company;

                            saleVM.Sale_Ship_ToVM.PhoneNumber = listDirection.shipping.address.telephone;


                            listDirection.shipping.address.street.ForEach(street => { saleVM.Sale_Ship_ToVM.Street += string.Format(" {0}", street); });



                        }
                    }
                    saleVM.ItemsFull = lst_items;
                    Orders.Add(saleVM);

                }


            }
            catch (Exception ex)
            {

                throw;
            }

            return Orders;

        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            string token=GetToken();
            string tokenDes = Newtonsoft.Json.JsonConvert.SerializeObject(token);
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            


            //// var client = new RestClient(this.Url + "orders?searchCriteria[filterGroups][0][filters][0][field]=status&searchCriteria[filterGroups][0][filters][0][value]=pending&searchCriteria[filter_groups][1][filters][1][condition_type]=from&searchCriteria[filter_groups][1][filters][1][field]=created_at&searchCriteria[filter_groups][1][filters][1][value]="+ StarDate+"&searchCriteria[filter_groups][2][filters][2][condition_type]=to&searchCriteria[filter_groups][2][filters][2][field]=created_at&searchCriteria[filter_groups][2][filters][2][value]="+ EndDate);
            //client.Timeout = -1;
            //var request = new RestRequest(Method.GET);
            //request.AddHeader("Authorization", "Bearer ndu2f9aap9ifvl1n1ui45zo3kqxu3uo4");
            //IRestResponse response = client.Execute(request);
            //Console.WriteLine(response.Content);

            //List<SaleFullIFields> list_SaleFullIFields = new List<SaleFullIFields>();

            // return list_SaleFullIFields;
            try

            {
               // Api.Helpers.Utilities.Log("LLego al sync");

                if (string.IsNullOrEmpty(token))
                    return Orders;

                //string IncludeIdSecret = string.Format("{0}:{1}", this.PublicKey, this.PrivateKey);
                //string Authorization = Convert.ToBase64String(Encoding.UTF8.GetBytes(IncludeIdSecret));

                string Parameters = "";
                Parameters += "searchCriteria[filter_groups][0][filters][0][field]=";
                Parameters += "status";
                Parameters += "&";
                Parameters += "searchCriteria[filter_groups][0][filters][0][value]=";
                Parameters += "pending";
                Parameters += "&";
                Parameters += "searchCriteria[filter_groups][0][filters][0][condition_type]=";
                Parameters += "eq";
                Parameters += "&";
                if (StarDate != null && EndDate != null)
                {
                    Parameters += "searchCriteria[filter_groups][1][filters][0][field]=";
                    Parameters += "created_at";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][1][filters][0][condition_type]=";
                    Parameters += "from";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][1][filters][0][value]=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", StarDate);
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][field]=";
                    Parameters += "created_at";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][condition_type]=";
                    Parameters += "to";
                    Parameters += "&";
                    Parameters += "searchCriteria[filter_groups][2][filters][0][value]=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", EndDate);

                }

                var client = new RestClient(this.Url + "orders?"+Parameters);
                
                    client.Timeout = -1;
                
                var request = new RestRequest(Method.GET);
                request.AddHeader("Authorization", $"Bearer {token}");
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                Orders OrdersRoot = Newtonsoft.Json.JsonConvert.DeserializeObject<Orders>(response.Content);

                if (OrdersRoot == null)
                    return Orders;

                //Api.Helpers.Utilities.Log("Trajo: " + OrdersRoot.total_count);
                foreach (var order in OrdersRoot.items)
                {
                    SaleFullIFields saleVM = new SaleFullIFields
                    {
                        PurchaseOrderCustomer = order.increment_id
                    };

                    List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                    foreach (var orderLine in order.items.Where(a=>a.parent_item==null && a.price>0))
                    {
                        saleVM.RequiredDate = DateTime.Parse(orderLine.created_at);

                        lst_items.Add(new SaleItemFullFields
                        {
                            ArticleSKU = orderLine.sku,
                            Amount = Convert.ToDecimal(orderLine.qty_ordered),
                            UnitPrice = Convert.ToDecimal(orderLine.row_total_incl_tax),
                            Description = orderLine.name,
                            RequiredDate = saleVM.RequiredDate
                        });
                    }
                    if (lst_items.Count() == 0)
                        continue;

                    if (order.billing_address != null)
                    {
                        saleVM.Sale_Invoice_To.City = order.billing_address.city;
                        saleVM.Sale_Invoice_To.Country = order.billing_address.country_id;
                        saleVM.Sale_Invoice_To.LegalName = order.billing_address.firstname;
                        saleVM.Sale_Invoice_To.LastName = order.billing_address.lastname;
                        saleVM.Sale_Invoice_To.Phone = order.billing_address.telephone;
                        
                    }
                    if (order.extension_attributes != null)
                    {
                        foreach (var listDirection in order.extension_attributes.shipping_assignments)
                        {
                            saleVM.Sale_Ship_ToVM.City = listDirection.shipping.address.city;
                            saleVM.Sale_Ship_ToVM.State = listDirection.shipping.address.region;
                            saleVM.Sale_Ship_ToVM.Name = string.Format("{0} {1}",  listDirection.shipping.address.firstname, listDirection.shipping.address.lastname);
                            saleVM.Sale_Ship_ToVM.PostalCode = listDirection.shipping.address.postcode;
                            saleVM.Sale_Ship_ToVM.ReferenceStreet = listDirection.shipping.address.company;

                            saleVM.Sale_Ship_ToVM.PhoneNumber = listDirection.shipping.address.telephone;


                            listDirection.shipping.address.street.ForEach(street => { saleVM.Sale_Ship_ToVM.Street +=string.Format(" {0}",street); });


                            
                        }
                        //saleVM.Sale_Ship_ToVM.City=order.extension_attributes.shipping_assignments.
                    }
                    saleVM.ItemsFull = lst_items;
                    Orders.Add(saleVM);

                }


            }
            catch (Exception ex)
            {

                throw;
            }

            return Orders;

        }
        private string GetToken()
        {
            try
                {
                var client = new RestClient(this.Url + "integration/admin/token");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                //request.AddHeader("Cookie", "PHPSESSID=a33f363f9d3cf973563e3c350c649f49");

                login log = new login() { password = this.PrivateKey, username = this.PublicKey };


                string JsonBody = Newtonsoft.Json.JsonConvert.SerializeObject(log);

                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return response.Content.ToString().Trim().Replace("\"", "");
                }
            }
            catch (Exception e)
            {
                
            }
            return "";
        }

        public class login
        {
            public login(){}
            public string username { get; set; }
            public string password { get; set; }
        }

        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Address
        {
            public string address_type { get; set; }
            public string city { get; set; }
            public string company { get; set; }
            public string country_id { get; set; }
            public string email { get; set; }
            public int entity_id { get; set; }
            public string firstname { get; set; }
            public string lastname { get; set; }
            public int parent_id { get; set; }
            public string postcode { get; set; }
            public string region { get; set; }
            public string region_code { get; set; }
            public int region_id { get; set; }
            public List<string> street { get; set; }
            public string telephone { get; set; }
        }

        public class BillingAddress
        {
            public string address_type { get; set; }
            public string city { get; set; }
            public string company { get; set; }
            public string country_id { get; set; }
            public string email { get; set; }
            public int entity_id { get; set; }
            public string firstname { get; set; }
            public string lastname { get; set; }
            public int parent_id { get; set; }
            public string postcode { get; set; }
            public string region { get; set; }
            public string region_code { get; set; }
            public int region_id { get; set; }
            public List<string> street { get; set; }
            public string telephone { get; set; }
        }

        public class ConfigurableItemOption
        {
            public string option_id { get; set; }
            public int option_value { get; set; }
        }

        public class ExtensionAttributes
        {
            public List<ConfigurableItemOption> configurable_item_options { get; set; }
            public List<ShippingAssignment> shipping_assignments { get; set; }
            public List<PaymentAdditionalInfo> payment_additional_info { get; set; }
            public List<object> applied_taxes { get; set; }
            public List<object> item_applied_taxes { get; set; }
        }

        public class Filter
        {
            public string field { get; set; }
            public string value { get; set; }
            public string condition_type { get; set; }
        }

        public class FilterGroup
        {
            public List<Filter> filters { get; set; }
        }

        public class Item
        {
            public string applied_rule_ids { get; set; }
            public string base_currency_code { get; set; }
            public int base_discount_amount { get; set; }
            public int base_grand_total { get; set; }
            public int base_discount_tax_compensation_amount { get; set; }
            public int base_shipping_amount { get; set; }
            public int base_shipping_discount_amount { get; set; }
            public int base_shipping_discount_tax_compensation_amnt { get; set; }
            public int base_shipping_incl_tax { get; set; }
            public int base_shipping_tax_amount { get; set; }
            public int base_subtotal { get; set; }
            public int base_subtotal_incl_tax { get; set; }
            public int base_tax_amount { get; set; }
            public int base_total_due { get; set; }
            public int base_to_global_rate { get; set; }
            public int base_to_order_rate { get; set; }
            public int billing_address_id { get; set; }
            public string created_at { get; set; }
            public string customer_email { get; set; }
            public string customer_firstname { get; set; }
            public int customer_group_id { get; set; }
            public int customer_is_guest { get; set; }
            public string customer_lastname { get; set; }
            public int customer_note_notify { get; set; }
            public int discount_amount { get; set; }
            public string discount_description { get; set; }
            public int email_sent { get; set; }
            public int entity_id { get; set; }
            public string global_currency_code { get; set; }
            public int grand_total { get; set; }
            public int discount_tax_compensation_amount { get; set; }
            public string increment_id { get; set; }
            public int is_virtual { get; set; }
            public string order_currency_code { get; set; }
            public string protect_code { get; set; }
            public int quote_id { get; set; }
            public string remote_ip { get; set; }
            public int shipping_amount { get; set; }
            public string shipping_description { get; set; }
            public int shipping_discount_amount { get; set; }
            public int shipping_discount_tax_compensation_amount { get; set; }
            public int shipping_incl_tax { get; set; }
            public int shipping_tax_amount { get; set; }
            public string state { get; set; }
            public string status { get; set; }
            public string store_currency_code { get; set; }
            public int store_id { get; set; }
            public string store_name { get; set; }
            public int store_to_base_rate { get; set; }
            public int store_to_order_rate { get; set; }
            public int subtotal { get; set; }
            public int subtotal_incl_tax { get; set; }
            public int tax_amount { get; set; }
            public int total_due { get; set; }
            public int total_item_count { get; set; }
            public int total_qty_ordered { get; set; }
            public string updated_at { get; set; }
            public int weight { get; set; }
            public List<Item> items { get; set; }
            public BillingAddress billing_address { get; set; }
            public Payment payment { get; set; }
            public List<object> status_histories { get; set; }
            public ExtensionAttributes extension_attributes { get; set; }
            public int amount_refunded { get; set; }
            public int base_amount_refunded { get; set; }
            public int base_discount_invoiced { get; set; }
            public int base_original_price { get; set; }
            public int base_price { get; set; }
            public int base_price_incl_tax { get; set; }
            public int base_row_invoiced { get; set; }
            public int base_row_total { get; set; }
            public int base_row_total_incl_tax { get; set; }
            public int base_tax_invoiced { get; set; }
            public int discount_invoiced { get; set; }
            public int discount_percent { get; set; }
            public int free_shipping { get; set; }
            public int is_qty_decimal { get; set; }
            public int item_id { get; set; }
            public string name { get; set; }
            public int no_discount { get; set; }
            public int order_id { get; set; }
            public int original_price { get; set; }
            public int price { get; set; }
            public int price_incl_tax { get; set; }
            public int product_id { get; set; }
            public string product_type { get; set; }
            public int qty_canceled { get; set; }
            public int qty_invoiced { get; set; }
            public int qty_ordered { get; set; }
            public int qty_refunded { get; set; }
            public int qty_shipped { get; set; }
            public int quote_item_id { get; set; }
            public int row_invoiced { get; set; }
            public int row_total { get; set; }
            public int row_total_incl_tax { get; set; }
            public int row_weight { get; set; }
            public string sku { get; set; }
            public int tax_invoiced { get; set; }
            public int tax_percent { get; set; }
            public ProductOption product_option { get; set; }
            public int? parent_item_id { get; set; }
            public ParentItem parent_item { get; set; }
        }

        public class ParentItem ///this is an order
        {
            public int amount_refunded { get; set; }
            public string applied_rule_ids { get; set; }
            public int base_amount_refunded { get; set; }
            public int base_discount_amount { get; set; }
            public int base_discount_invoiced { get; set; }
            public int base_discount_tax_compensation_amount { get; set; }
            public int base_original_price { get; set; }
            public int base_price { get; set; }
            public int base_price_incl_tax { get; set; }
            public int base_row_invoiced { get; set; }
            public int base_row_total { get; set; }
            public int base_row_total_incl_tax { get; set; }
            public int base_tax_amount { get; set; }
            public int base_tax_invoiced { get; set; }
            public string created_at { get; set; }
            public int discount_amount { get; set; }
            public int discount_invoiced { get; set; }
            public int discount_percent { get; set; }
            public int free_shipping { get; set; }
            public int discount_tax_compensation_amount { get; set; }
            public int is_qty_decimal { get; set; }
            public int is_virtual { get; set; }
            public int item_id { get; set; }
            public string name { get; set; }
            public int no_discount { get; set; }
            public int order_id { get; set; }
            public int original_price { get; set; }
            public int price { get; set; }
            public int price_incl_tax { get; set; }
            public int product_id { get; set; }
            public string product_type { get; set; }
            public int qty_canceled { get; set; }
            public int qty_invoiced { get; set; }
            public int qty_ordered { get; set; }
            public int qty_refunded { get; set; }
            public int qty_shipped { get; set; }
            public int quote_item_id { get; set; }
            public int row_invoiced { get; set; }
            public int row_total { get; set; }
            public int row_total_incl_tax { get; set; }
            public int row_weight { get; set; }
            public string sku { get; set; }
            public int store_id { get; set; }
            public int tax_amount { get; set; }
            public int tax_invoiced { get; set; }
            public int tax_percent { get; set; }
            public string updated_at { get; set; }
            public int weight { get; set; }
            public ProductOption product_option { get; set; }
        }

        public class Payment
        {
            public object account_status { get; set; }
            public List<string> additional_information { get; set; }
            public int amount_ordered { get; set; }
            public int base_amount_ordered { get; set; }
            public int base_shipping_amount { get; set; }
            public string cc_exp_year { get; set; }
            public object cc_last4 { get; set; }
            public string cc_ss_start_month { get; set; }
            public string cc_ss_start_year { get; set; }
            public int entity_id { get; set; }
            public string method { get; set; }
            public int parent_id { get; set; }
            public int shipping_amount { get; set; }
        }

        public class PaymentAdditionalInfo
        {
            public string key { get; set; }
            public string value { get; set; }
        }

        public class ProductOption
        {
            public ExtensionAttributes extension_attributes { get; set; }
        }

        public class Orders
        {
            public List<Item> items { get; set; }//orders
            public SearchCriteria search_criteria { get; set; }
            public int total_count { get; set; }
        }

        public class SearchCriteria
        {
            public List<FilterGroup> filter_groups { get; set; }
        }

        public class Shipping //datos de envio
        {
            public Address address { get; set; }
            public string method { get; set; }
            public Total total { get; set; }
        }

        public class ShippingAssignment //asignacion de envio
        {
            public Shipping shipping { get; set; }
            public List<Item> items { get; set; }
        }

        public class Total
        {
            public int base_shipping_amount { get; set; }
            public int base_shipping_discount_amount { get; set; }
            public int base_shipping_discount_tax_compensation_amnt { get; set; }
            public int base_shipping_incl_tax { get; set; }
            public int base_shipping_tax_amount { get; set; }
            public int shipping_amount { get; set; }
            public int shipping_discount_amount { get; set; }
            public int shipping_discount_tax_compensation_amount { get; set; }
            public int shipping_incl_tax { get; set; }
            public int shipping_tax_amount { get; set; }
        }


    }
}