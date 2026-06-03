using ITNS.ERP.Services;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_Walmart : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }
        

        public Sync_Walmart(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey); 
            this.PublicKey = PublicKey;
        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            TokenInfo TokenData = GetTokenWallmart();
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();

            try
            {

                Api.Helpers.Utilities.Log("LLego al sync");

                if (string.IsNullOrEmpty(TokenData.access_token))
                    return Orders;


                string IncludeIdSecret = string.Format("{0}:{1}", this.PublicKey, this.PrivateKey);
                string Authorization = Convert.ToBase64String(Encoding.UTF8.GetBytes(IncludeIdSecret));

                string Parameters = "";
                Parameters += "statusCodeFilter=";
                Parameters += "Acknowledged";//Cancelled
                Parameters += "&";
                Parameters += "limit=";
                Parameters += "100";
                Parameters += "&";
                Parameters += "cursorMark=";
                Parameters += "*";
                if (StarDate != null && EndDate!=null)
                {
                    Parameters += "&";
                    Parameters += "createdStartDate=";
                    Parameters += string.Format("{0:yyyy-MM-dd}T1:00:12.355-09:30 ", StarDate);
                    Parameters += "&";
                    Parameters += "createdEndDate=";
                    Parameters+= string.Format("{0:yyyy-MM-dd}T24:59:12.355-09:30 ", EndDate);

                }
            

                var client = new RestClient(string.Format( this.Url + "/v3/orders/cursor?"+Parameters))
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("WM_SEC.ACCESS_TOKEN", TokenData.access_token);
                request.AddHeader("WM_MARKET", "mx");
                request.AddHeader("WM_QOS.CORRELATION_ID", Guid.NewGuid().ToString());
                request.AddHeader("WM_SVC.NAME", "Walmart Service Name");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Basic " + Authorization);

                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                OrdersWalmart ordersWalmartAcknowledged = Newtonsoft.Json.JsonConvert.DeserializeObject<OrdersWalmart>(response.Content);
                
                if (ordersWalmartAcknowledged == null)
                    return Orders;

                Api.Helpers.Utilities.Log("Trajo: "+ordersWalmartAcknowledged.order.Count());

                foreach (var order in ordersWalmartAcknowledged.order)
                {
                    SaleFullIFields saleVM = new SaleFullIFields
                    {
                        PurchaseOrderCustomer = order.purchaseOrderId
                    };

                    List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                    foreach (var orderLine in order.orderLines)
                    {
                        saleVM.RequiredDate = orderLine.promiseDeliveryDate;

                        lst_items.Add(new SaleItemFullFields
                        {
                            ArticleSKU = orderLine.item.sku,
                            Amount = decimal.Parse(orderLine.orderLineQuantity.amount),
                            UnitPrice = decimal.Parse(orderLine.item.unitPrice.amount),
                            Description = orderLine.soPrimeLineSubLineNo,
                            RequiredDate = orderLine.promiseDeliveryDate
                        });
                    }

                    if (lst_items.Count() == 0)
                        continue;

                    if (order.billingInfo != null)
                    {
                 
                        saleVM.Sale_Invoice_To.RFC = order.rfc;
                        saleVM.Sale_Invoice_To.UseCfdi = order.cfdi;
                        saleVM.Sale_Invoice_To.PaymentMethod = order.paymentMethod;
                        saleVM.Sale_Invoice_To.Phone = order.billingInfo.phone;
                        saleVM.Sale_Invoice_To.LegalName = order.billingInfo.postalAddress.name;
           
                       
                        saleVM.Sale_Ship_ToVM.Street = order.shippingInfo.postalAddress.address1;
                        saleVM.Sale_Ship_ToVM.OutdoorNumber = order.shippingInfo.postalAddress.address2;
                        saleVM.Sale_Ship_ToVM.Colony = order.shippingInfo.postalAddress.address3;

                        saleVM.Sale_Invoice_To.Address4 = order.billingInfo.postalAddress.address4;

                        //saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1}", order.shippingInfo.postalAddress.address5, order.shippingInfo.postalAddress.address6);


                        saleVM.Sale_Invoice_To.City = order.billingInfo.postalAddress.city;
                        saleVM.Sale_Invoice_To.State = order.billingInfo.postalAddress.state;
                        
                        saleVM.Sale_Invoice_To.PostalCode = order.billingInfo.postalAddress.postalCode;
                    }

                    if (order.shippingInfo != null)
                    {
                        saleVM.Sale_Ship_ToVM.CustomerEmailId = order.customerEmailId;
                        //saleVM.Sale_Ship_ToVM.Active = true;
                        saleVM.Sale_Ship_ToVM.PhoneNumber = order.shippingInfo.phone;
                        saleVM.Sale_Ship_ToVM.Name = order.shippingInfo.postalAddress.name;
                        saleVM.Sale_Ship_ToVM.PostalCode = order.shippingInfo.postalAddress.postalCode;

                        if (order.shippingInfo.postalAddress.city == "CIUDAD DE MEXICO" && order.shippingInfo.postalAddress.state == "DISTRITO FEDERAL")
                        {
                            saleVM.Sale_Ship_ToVM.City = order.shippingInfo.postalAddress.address4;
                            saleVM.Sale_Ship_ToVM.State = order.shippingInfo.postalAddress.city;
                        }
                        else
                        {
                            saleVM.Sale_Ship_ToVM.City = order.shippingInfo.postalAddress.city;
                            saleVM.Sale_Ship_ToVM.State = order.shippingInfo.postalAddress.state;
                        }

                        saleVM.Sale_Ship_ToVM.Street = order.shippingInfo.postalAddress.address1;
                        saleVM.Sale_Ship_ToVM.OutdoorNumber = order.shippingInfo.postalAddress.address2;
                        saleVM.Sale_Ship_ToVM.Colony =order.shippingInfo.postalAddress.address3;
                        

                        saleVM.Sale_Ship_ToVM.ReferenceStreet =string.Format("{0} / {1}", order.shippingInfo.postalAddress.address5, order.shippingInfo.postalAddress.address6);

                    }

                    saleVM.ItemsFull = lst_items;
                    Orders.Add(saleVM);
                }
          

            
            }
            catch (Exception e)
            {
                Api.Helpers.Utilities.Log(e.Message);


            }

            Api.Helpers.Utilities.Log("Total pasados a lista: "+ Orders.Count());
            return Orders;
        }

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            TokenInfo TokenData = GetTokenWallmart();
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();

            try
            {
                Api.Helpers.Utilities.Log("LLego al sync");

                if (string.IsNullOrEmpty(TokenData.access_token))
                    return Orders;


                string IncludeIdSecret = string.Format("{0}:{1}", this.PublicKey, this.PrivateKey);
                string Authorization = Convert.ToBase64String(Encoding.UTF8.GetBytes(IncludeIdSecret));

                string Parameters = "";
                Parameters += "statusCodeFilter=";
                Parameters += "Cancelled";//
                Parameters += "&";
                Parameters += "limit=";
                Parameters += "100";
                Parameters += "&";
                Parameters += "cursorMark=";
                Parameters += "*";
                if (StarDate != null && EndDate != null)
                {
                    Parameters += "&";
                    Parameters += "createdStartDate=";
                    Parameters += string.Format("{0:yyyy-MM-dd}T1:00:12.355-09:30 ", StarDate);
                    Parameters += "&";
                    Parameters += "createdEndDate=";
                    Parameters += string.Format("{0:yyyy-MM-dd}T24:59:12.355-09:30 ", EndDate);
                }

                var client = new RestClient(string.Format(this.Url + "/v3/orders/cursor?" + Parameters))
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("WM_SEC.ACCESS_TOKEN", TokenData.access_token);
                request.AddHeader("WM_MARKET", "mx");
                request.AddHeader("WM_QOS.CORRELATION_ID", Guid.NewGuid().ToString());
                request.AddHeader("WM_SVC.NAME", "Walmart Service Name");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Basic " + Authorization);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                OrdersWalmart ordersWalmartAcknowledged = Newtonsoft.Json.JsonConvert.DeserializeObject<OrdersWalmart>(response.Content);

                if (ordersWalmartAcknowledged == null)
                    return Orders;

                Api.Helpers.Utilities.Log("Trajo: " + ordersWalmartAcknowledged.order.Count());

                foreach (var order in ordersWalmartAcknowledged.order)
                {
                    SaleFullIFields saleVM = new SaleFullIFields
                    {
                        PurchaseOrderCustomer = order.purchaseOrderId
                    };

                    List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                    foreach (var orderLine in order.orderLines)
                    {
                        saleVM.RequiredDate = orderLine.promiseDeliveryDate;

                        lst_items.Add(new SaleItemFullFields
                        {
                            ArticleSKU = orderLine.item.sku,
                            Amount = decimal.Parse(orderLine.orderLineQuantity.amount),
                            UnitPrice = decimal.Parse(orderLine.item.unitPrice.amount),
                            Description = orderLine.soPrimeLineSubLineNo,
                            RequiredDate = orderLine.promiseDeliveryDate
                        });
                    }

                    if (lst_items.Count() == 0)
                        continue;

                    if (order.billingInfo != null)
                    {
                        saleVM.Sale_Invoice_To.RFC = order.rfc;
                        saleVM.Sale_Invoice_To.UseCfdi = order.cfdi;
                        saleVM.Sale_Invoice_To.PaymentMethod = order.paymentMethod;
                        saleVM.Sale_Invoice_To.Phone = order.billingInfo.phone;
                        saleVM.Sale_Invoice_To.LegalName = order.billingInfo.postalAddress.name;


                        saleVM.Sale_Ship_ToVM.Street = order.shippingInfo.postalAddress.address1;
                        saleVM.Sale_Ship_ToVM.OutdoorNumber = order.shippingInfo.postalAddress.address2;
                        saleVM.Sale_Ship_ToVM.Colony = order.shippingInfo.postalAddress.address3;

                        saleVM.Sale_Invoice_To.Address4 = order.billingInfo.postalAddress.address4;

                        //saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1}", order.shippingInfo.postalAddress.address5, order.shippingInfo.postalAddress.address6);

                        saleVM.Sale_Invoice_To.City = order.billingInfo.postalAddress.city;
                        saleVM.Sale_Invoice_To.State = order.billingInfo.postalAddress.state;

                        saleVM.Sale_Invoice_To.PostalCode = order.billingInfo.postalAddress.postalCode;
                    }

                    if (order.shippingInfo != null)
                    {
                        saleVM.Sale_Ship_ToVM.CustomerEmailId = order.customerEmailId;
                        //saleVM.Sale_Ship_ToVM.Active = true;
                        saleVM.Sale_Ship_ToVM.PhoneNumber = order.shippingInfo.phone;
                        saleVM.Sale_Ship_ToVM.Name = order.shippingInfo.postalAddress.name;
                        saleVM.Sale_Ship_ToVM.PostalCode = order.shippingInfo.postalAddress.postalCode;

                        if (order.shippingInfo.postalAddress.city == "CIUDAD DE MEXICO" && order.shippingInfo.postalAddress.state == "DISTRITO FEDERAL")
                        {
                            saleVM.Sale_Ship_ToVM.City = order.shippingInfo.postalAddress.address4;
                            saleVM.Sale_Ship_ToVM.State = order.shippingInfo.postalAddress.city;
                        }
                        else
                        {
                            saleVM.Sale_Ship_ToVM.City = order.shippingInfo.postalAddress.city;
                            saleVM.Sale_Ship_ToVM.State = order.shippingInfo.postalAddress.state;
                        }

                        saleVM.Sale_Ship_ToVM.Street = order.shippingInfo.postalAddress.address1;
                        saleVM.Sale_Ship_ToVM.OutdoorNumber = order.shippingInfo.postalAddress.address2;
                        saleVM.Sale_Ship_ToVM.Colony = order.shippingInfo.postalAddress.address3;


                        saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1}", order.shippingInfo.postalAddress.address5, order.shippingInfo.postalAddress.address6);

                    }

                    saleVM.ItemsFull = lst_items;
                    Orders.Add(saleVM);
                }



            }
            catch (Exception e)
            {
                Api.Helpers.Utilities.Log(e.Message);

            }

            Api.Helpers.Utilities.Log("Total pasados a lista: " + Orders.Count());
            return Orders;
        }

        private TokenInfo GetTokenWallmart()
        {
            TokenInfo tokenInfo = new TokenInfo();
            try
            {
                string IncludeIdSecret = string.Format("{0}:{1}", this.PublicKey, this.PrivateKey);
                string Authorization = Convert.ToBase64String(Encoding.UTF8.GetBytes(IncludeIdSecret));

                string TempUUID = Guid.NewGuid().ToString();
                var client = new RestClient(this.Url + "/v3/token")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("WM_MARKET", "mx");
                request.AddHeader("WM_QOS.CORRELATION_ID", TempUUID);
                request.AddHeader("WM_SVC.NAME", "Walmart Service Name");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", "Basic " + Authorization);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("grant_type", "client_credentials");
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                tokenInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenInfo>(response.Content);
                Api.Helpers.Utilities.Log("respuesta get Token: "+response.Content);
            }
            catch (Exception e)
            {
                Api.Helpers.Utilities.Log(e.Message);

            }
      
            
            return tokenInfo;
        }

    }

     class TokenInfo
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string expires_in { get; set; }

        public TokenInfo() { }
    }

     class OrdersWalmart
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);

        public Meta meta { get; set; }
        public List<Order> order { get; set; }

        public class Meta
        {
            public int totalCount { get; set; }
            public int limit { get; set; }
            public string nextCursorMark { get; set; }
        }

        public class PostalAddress
        {
            public string name { get; set; }
            public string address1 { get; set; }//Calle
            public string address2 { get; set; }//numero
            public string address3 { get; set; }//colonuia
            public string address4 { get; set; }//Ciudad
            public string address5 { get; set; }//ebtre calles
            public string address6 { get; set; }//entre calle
            public string city { get; set; }
            public string state { get; set; }
            public string postalCode { get; set; }
            public string country { get; set; }
        }

        public class ShippingInfo
        {
            public string phone { get; set; }
            public DateTime estimatedDeliveryDate { get; set; }
            public PostalAddress postalAddress { get; set; }
        }

        public class BillingInfo
        {
            public string phone { get; set; }
            public PostalAddress postalAddress { get; set; }
        }

        public class UnitPrice
        {
            public string currency { get; set; }
            public string amount { get; set; }
        }

        public class Item
        {
            public string upc { get; set; }
            public string offerId { get; set; }
            public string productName { get; set; }
            public string sku { get; set; }
            public string condition { get; set; }
            public string imageUrl { get; set; }
            public UnitPrice unitPrice { get; set; }
        }

        public class ChargeAmount
        {
            public string currency { get; set; }
            public string amount { get; set; }
        }

        public class TaxAmount
        {
            public string currency { get; set; }
            public string amount { get; set; }
        }

        public class Tax
        {
            public string taxName { get; set; }
            public TaxAmount taxAmount { get; set; }
        }

        public class Charge
        {
            public string chargeType { get; set; }
            public string chargeName { get; set; }
            public ChargeAmount chargeAmount { get; set; }
            public List<Tax> tax { get; set; }
        }

        public class OrderLineQuantity
        {
            public string unitOfMeasurement { get; set; }
            public string amount { get; set; }
        }

        public class StatusQuantity
        {
            public string unitOfMeasurement { get; set; }
            public string amount { get; set; }
        }

        public class OrderLineStatu
        {
            public string status { get; set; }
            public string statusCode { get; set; }
            public DateTime statusDate { get; set; }
            public StatusQuantity statusQuantity { get; set; }
        }

        public class Seller
        {
            public string id { get; set; }
            public string name { get; set; }
            public string shipNodeType { get; set; }
        }

        public class OrderLine
        {
            public string primeLineNumber { get; set; }
            public string coLineNumber { get; set; }
            public Item item { get; set; }
            public List<Charge> charges { get; set; }
            public OrderLineQuantity orderLineQuantity { get; set; }
            public List<OrderLineStatu> orderLineStatus { get; set; }
            public string shippingMethod { get; set; }
            public string soPrimeLineSubLineNo { get; set; }
            public DateTime promiseDeliveryDate { get; set; }
            public string isMSIEnabled { get; set; }
            public Seller seller { get; set; }
        }

        public class Quantity
        {
            public string unitOfMeasurement { get; set; }
            public string amount { get; set; }
        }

        public class ShipmentLine
        {
            public string primeLineNo { get; set; }
            public string shipmentLineNo { get; set; }
            public Quantity quantity { get; set; }
        }

        public class ShipmentAdditionalDate
        {
            public DateTime shipmentActualCreatedDate { get; set; }
            public DateTime expectedShipmentACKDate { get; set; }
            public DateTime shipmentACKDate { get; set; }
            public DateTime expectedShipmentShippedDate { get; set; }
        }

        public class Shipment
        {
            public List<ShipmentLine> shipmentLines { get; set; }
            public string shipmentNo { get; set; }
            public string packageNo { get; set; }
            public string isSellerOwnedShipment { get; set; }
            public string carrier { get; set; }
            public ShipmentAdditionalDate shipmentAdditionalDate { get; set; }
        }

        public class OrderTotal
        {
            public string currency { get; set; }
            public string amount { get; set; }
        }

        public class Order
        {
            public string purchaseOrderId { get; set; }
            public string customerOrderId { get; set; }
            public string customerEmailId { get; set; }
            public DateTime orderDate { get; set; }
            public ShippingInfo shippingInfo { get; set; }
            public BillingInfo billingInfo { get; set; }
            public string totalLines { get; set; }
            public string totalQuantity { get; set; }
            public List<OrderLine> orderLines { get; set; }
            public List<Shipment> shipments { get; set; }
            public OrderTotal orderTotal { get; set; }
            public string rfc { get; set; }
            public string paymentMethod { get; set; }
            public string cfdi { get; set; }
        }




    }
}