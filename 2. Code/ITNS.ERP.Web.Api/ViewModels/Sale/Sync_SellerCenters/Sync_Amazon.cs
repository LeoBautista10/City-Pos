using ITNS.ERP.Services;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_Amazon : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }


        public Sync_Amazon(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey);
            this.PublicKey = PublicKey;
        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            TokenInfoo TokenData = GetTokenAmazon();
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();

            try
            {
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

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            TokenInfoo TokenData = GetTokenAmazon();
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

        private TokenInfoo GetTokenAmazon()
        {
            TokenInfoo tokenInfo = new TokenInfoo();
            try
            {
                var client = new RestClient(this.Url + "/auth/o2/token")
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("grant_type", "client_credentials");
                request.AddParameter("client_id", this.PublicKey);
                request.AddParameter("client_secret", this.PrivateKey);
                request.AddParameter("scope", "appstore::apps:readwrite");
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                tokenInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenInfoo>(response.Content);
                Api.Helpers.Utilities.Log("respuesta get Token: " + response.Content);
            }
            catch (Exception e)
            {
                Api.Helpers.Utilities.Log(e.Message);
            }

            return tokenInfo;
        }

    }

    class TokenInfoo
    {
        public string access_token { get; set; }
        public string expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }

        public TokenInfoo() { }
    }

}