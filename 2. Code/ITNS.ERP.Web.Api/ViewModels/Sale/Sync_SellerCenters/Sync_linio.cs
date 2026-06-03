using ITNS.ERP.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_linio : B_Sync_SellerCenters
    {
        public override string Url { get; set; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }

        public Sync_linio(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey);
            this.PublicKey = PublicKey;
            ////var xxx = Get_OrderItemsLinio("9193012");
            ////var xx1 = Get_OrderItemsLinio("8778990");
        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            try
            {

                //Parametros comunes de conexion
                string format = "JSON"; //XML, JSON
                string userId = this.PublicKey;
                string apiKey = this.PrivateKey;
                string version = "1.0";
                //string timeStamp = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-ddTHH:mm:ss-05:00");
                //string CreatedAfter = DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM-dd"); 
                string timeStamp = DateTime.UtcNow.ToString("O");
                string CreatedAfter = DateTime.UtcNow.AddMonths(-1).ToString("O");
                //CreatedAfter += ("T00:00:00-05:00");


                string pars = "";
                pars += "Action=GetOrders";
                pars += "&";
                pars += "CreatedAfter=";
                pars += CreatedAfter; //"2021-10-29T00%3A00%3A00";
                pars += "&";
                pars += "Format=";
                pars += format;
                pars += "&";
                pars += "Status=";
                pars += "ready_to_ship";
                pars += "&";
                pars += "Timestamp=";
                pars += timeStamp;//"2022-04-29T17%3A19%3A33-05%3A00";
                pars += "&";
                pars += "UserID=";
                pars += userId;
                pars += "&";
                pars += "Version=";
                pars += version;

                Encoding encoding = Encoding.UTF8;

                ////Modificando caracteres especiales para url de api linio
                var escapedSignature = System.Net.WebUtility.UrlEncode(pars);
                escapedSignature = Regex.Replace(escapedSignature, "(%[0-9a-f]{2})", c => c.Value.ToLowerInvariant());
                escapedSignature = Regex.Replace(escapedSignature, "(%3d|%3D)", c => "=");
                escapedSignature = Regex.Replace(escapedSignature, "(%26)", c => "&");


                //Generando hash
                var keyByte = encoding.GetBytes(apiKey);
                string generatedSignature;
                using (var hmacsha256 = new HMACSHA256(keyByte))
                {
                    hmacsha256.ComputeHash(encoding.GetBytes(escapedSignature));
                    generatedSignature = ByteToString(hmacsha256.Hash).ToLower();
                }

                //Construyendo url para solicitud a linio
                // var url = string.Format(this.Url + "/?{0}&Signature={1}", pars, generatedSignature); //GenerateSignature(pars));
                var url = string.Format(this.Url + "/?{0}&Signature={1}", escapedSignature, GenerateSignature(pars));

                var client = new RestClient(url)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                IRestResponse response = client.Execute(request);

                OrdersLinio.Root ordersLinio = Newtonsoft.Json.JsonConvert.DeserializeObject<OrdersLinio.Root>(response.Content);


                if (ordersLinio?.SuccessResponse?.Body?.Orders?.Order != null)
                {
                    //var OrdersReadyToShip = ordersLinio.SuccessResponse.Body.Orders.Order.Where(a => a.Statuses.Status == "ready_to_ship" );
                    foreach (var order in ordersLinio.SuccessResponse.Body.Orders.Order)//OrdersReadyToShip)
                    {
                        SaleFullIFields saleVM = new SaleFullIFields
                        {
                            PurchaseOrderCustomer = order.OrderId,
                            RequiredDate = DateTime.Parse(order.PromisedShippingTime)
                        };

                        List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                        var orderItems = Get_OrderItemsLinio(order.OrderId);

                        if (orderItems == null || orderItems.Count<=0)
                            continue;



                        foreach(var item in orderItems)
                        {
                            lst_items.Add(new SaleItemFullFields()
                            {
                                ArticleSKU = item.Sku,
                                Amount = 1,//Investigar de donde se sacara
                                UnitPrice = decimal.Parse(item.ItemPrice),
                                Description = item.OrderItemId.ToString(),
                                RequiredDate = DateTime.Parse(item.PromisedShippingTime)
                            });
                        }
                        

                        if (lst_items.Count() == 0)
                            continue;

                        if (order.AddressBilling != null)
                        {
                            saleVM.Sale_Invoice_To.LegalName = order.AddressBilling.FirstName;
                            saleVM.Sale_Invoice_To.LastName = order.AddressBilling.LastName;
                            saleVM.Sale_Invoice_To.Phone = order.AddressBilling.Phone;
                            saleVM.Sale_Invoice_To.Phone2 = order.AddressBilling.Phone2;
                            saleVM.Sale_Invoice_To.PostalCode = order.AddressBilling.PostCode;
                            saleVM.Sale_Invoice_To.Country = order.AddressBilling.Country;

                            saleVM.Sale_Ship_ToVM.Street = order.AddressBilling.Address1;
                            //.Sale_Ship_ToVM.ReferenceStreet = "Hola Mundo";
                            saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1} / {2}", order.AddressShipping.Address2, order.AddressShipping.Address3, order.AddressShipping.Address4);


                            string state = "", city = "";
                            if (!string.IsNullOrEmpty(order.AddressBilling.City))
                            {
                                string[] cityStateList = order.AddressBilling.City.Split(',');

                                switch (cityStateList.Length)
                                {
                                    case 3:
                                        state = cityStateList[1];
                                        city = cityStateList[2];
                                        break;
                                    case 2:
                                        state = cityStateList[0];
                                        city = cityStateList[1];
                                        break;
                                    default:
                                        if (cityStateList.Length == 1)
                                        {
                                            state = cityStateList[0];
                                        }
                                        break;
                                }
                                

                            }

                            saleVM.Sale_Ship_ToVM.City = city;//order.AddressShipping.City;
                            saleVM.Sale_Invoice_To.State = state;//string.Format("{1}", order.AddressShipping.City);

                        }

                        if (order.AddressShipping != null)
                        {
                            saleVM.Sale_Ship_ToVM.Name = order.AddressShipping.FirstName;
                            saleVM.Sale_Invoice_To.LastName = order.AddressShipping.LastName;
                            saleVM.Sale_Ship_ToVM.PhoneNumber = order.AddressShipping.Phone;
                            saleVM.Sale_Invoice_To.Phone2 = order.AddressShipping.Phone2;
                            saleVM.Sale_Ship_ToVM.Street = order.AddressShipping.Address1;
                            //saleVM.Sale_Ship_ToVM.ReferenceStreet = "Hola Mundo";
                            saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1} / {2}", order.AddressShipping.Address2, order.AddressShipping.Address3, order.AddressShipping.Address4);

                            string state = "", city = "";
                            if (!string.IsNullOrEmpty(order.AddressBilling.City))
                            {
                                string[] cityStateList = order.AddressBilling.City.Split(',');

                                switch (cityStateList.Length)
                                {
                                    case 3:
                                        state = cityStateList[1];
                                        city = cityStateList[2];
                                        break;
                                    case 2:
                                        state = cityStateList[0];
                                        city = cityStateList[1];
                                        break;
                                    default:
                                        if (cityStateList.Length == 1)
                                        {
                                            state = cityStateList[0];
                                        }
                                        break;
                                }


                            }

                            saleVM.Sale_Ship_ToVM.City = city;//order.AddressShipping.City;
                            saleVM.Sale_Ship_ToVM.State = state;//string.Format("{1}", order.AddressShipping.City);
                            saleVM.Sale_Ship_ToVM.PostalCode = order.AddressShipping.PostCode;
                            saleVM.Sale_Invoice_To.Country = order.AddressShipping.Country;
                        }
                        saleVM.ItemsFull = lst_items;
                        Orders.Add(saleVM);
                    }

                }

            }
            catch (Exception e)
                {


            }
            return Orders;
        }

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {

            List<SaleFullIFields> Orders = new List<SaleFullIFields>();
            try
            {
                //Parametros comunes de conexion
                string format = "JSON"; //XML, JSON
                string userId = this.PublicKey;
                string apiKey = this.PrivateKey;
                string version = "1.0";
                string timeStamp = DateTime.UtcNow.ToString("O");
                string CreatedAfter = DateTime.UtcNow.AddMonths(-1).ToString("O");
                //CreatedAfter += ("T00:00:00-05:00");

                string pars = "";
                pars += "Action=GetOrders";
                pars += "&";
                pars += "CreatedAfter=";
                pars += CreatedAfter; //"2021-10-29T00%3A00%3A00";
                pars += "&";
                pars += "Format=";
                pars += format;
                pars += "&";
                pars += "Status=";
                pars += "ready_to_ship";
                pars += "&";
                pars += "Timestamp=";
                pars += timeStamp;//"2022-04-29T17%3A19%3A33-05%3A00";
                pars += "&";
                pars += "UserID=";
                pars += userId;
                pars += "&";
                pars += "Version=";
                pars += version;


                Encoding encoding = Encoding.UTF8;

                ////Modificando caracteres especiales para url de api linio
                var escapedSignature = System.Net.WebUtility.UrlEncode(pars);
                escapedSignature = Regex.Replace(escapedSignature, "(%[0-9a-f]{2})", c => c.Value.ToLowerInvariant());
                escapedSignature = Regex.Replace(escapedSignature, "(%3d|%3D)", c => "=");
                escapedSignature = Regex.Replace(escapedSignature, "(%26)", c => "&");


                //Generando hash
                var keyByte = encoding.GetBytes(apiKey);
                string generatedSignature;
                using (var hmacsha256 = new HMACSHA256(keyByte))
                {
                    hmacsha256.ComputeHash(encoding.GetBytes(escapedSignature));
                    generatedSignature = ByteToString(hmacsha256.Hash).ToLower();
                }

                //Construyendo url para solicitud a linio
                //var url = string.Format(this.Url + "/?{0}&Signature={1}", pars, generatedSignature); //GenerateSignature(pars));

                var url = string.Format(this.Url + "/?{0}&Signature={1}", escapedSignature, GenerateSignature(pars));


                var client = new RestClient(url)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                IRestResponse response = client.Execute(request);


                OrdersLinio.Root ordersLinio = Newtonsoft.Json.JsonConvert.DeserializeObject<OrdersLinio.Root>(response.Content);

                if (ordersLinio?.SuccessResponse?.Body?.Orders?.Order != null)
                {
                    //var OrdersReadyToShip = ordersLinio.SuccessResponse.Body.Orders.Order.Where(a => a.Statuses.Status == "ready_to_ship");

                    foreach (var order in ordersLinio.SuccessResponse.Body.Orders.Order)
                    {
                        SaleFullIFields saleVM = new SaleFullIFields
                        {
                            PurchaseOrderCustomer = order.OrderNumber,
                            RequiredDate = DateTime.Parse(order.PromisedShippingTime)
                        };

                        List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                        var orderItems = Get_OrderItemsLinio(order.OrderId);

                        if (orderItems == null || orderItems.Count <= 0)
                            continue;



                        foreach (var item in orderItems)
                        {
                            lst_items.Add(new SaleItemFullFields()
                            {
                                ArticleSKU = item.Sku,
                                Amount = 1,//Investigar de donde se sacara
                                UnitPrice = decimal.Parse(item.ItemPrice),
                                Description = item.OrderItemId.ToString(),
                                RequiredDate = DateTime.Parse(item.PromisedShippingTime)
                            });
                        }


                        ////////////lst_items.Add(new SaleItemFullFields()
                        ////////////{
                        ////////////    ArticleSKU = orderItem.Sku,
                        ////////////    Amount = 1,//Investigar de donde se sacara
                        ////////////    UnitPrice = decimal.Parse(orderItem.ItemPrice),
                        ////////////    Description = orderItem.OrderItemId.ToString(),
                        ////////////    RequiredDate = DateTime.Parse(orderItem.PromisedShippingTime)
                        ////////////});

                        //foreach (var orderItem in ItemsLinio.SuccessResponse.Body.OrderItems.OrderItem)
                        //{
                        //    lst_items.Add(new SaleItemFullFields()
                        //    {
                        //        ArticleSKU = orderItem.Sku,
                        //        Amount = 1,//Investigar de donde se sacara
                        //        UnitPrice = decimal.Parse(orderItem.ItemPrice),
                        //        Description = orderItem.OrderItemId.ToString(),
                        //        RequiredDate = DateTime.Parse(orderItem.PromisedShippingTime)
                        //    });
                        //}



                        if (lst_items.Count() == 0)
                            continue;

                        foreach (var orderLine in order.OrderNumber)
                        {
                            saleVM.RequiredDate = DateTime.Parse(order.PromisedShippingTime);


                            if (order.AddressBilling != null)
                            {
                                saleVM.Sale_Invoice_To.LegalName = order.AddressBilling.FirstName;
                                saleVM.Sale_Invoice_To.LastName = order.AddressBilling.LastName;
                                saleVM.Sale_Invoice_To.Phone = order.AddressBilling.Phone;
                                saleVM.Sale_Invoice_To.Phone2 = order.AddressBilling.Phone2;
                                saleVM.Sale_Invoice_To.PostalCode = order.AddressBilling.PostCode;
                                saleVM.Sale_Invoice_To.Country = order.AddressBilling.Country;

                                saleVM.Sale_Ship_ToVM.Street = order.AddressBilling.Address1;
                                //.Sale_Ship_ToVM.ReferenceStreet = "Hola Mundo";
                                saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1} / {2}", order.AddressShipping.Address2, order.AddressShipping.Address3, order.AddressShipping.Address4);


                                string state = "", city = "";
                                if (!string.IsNullOrEmpty(order.AddressBilling.City))
                                {
                                    string[] cityStateList = order.AddressBilling.City.Split(',');

                                    switch (cityStateList.Length)
                                    {
                                        case 3:
                                            state = cityStateList[1];
                                            city = cityStateList[2];
                                            break;
                                        case 2:
                                            state = cityStateList[0];
                                            city = cityStateList[1];
                                            break;
                                        default:
                                            if (cityStateList.Length == 1)
                                            {
                                                state = cityStateList[0];
                                            }
                                            break;
                                    }

                                }

                                saleVM.Sale_Ship_ToVM.City = city;//order.AddressShipping.City;
                                saleVM.Sale_Invoice_To.State = state;//string.Format("{1}", order.AddressShipping.City);

                            }

                            if (order.AddressShipping != null)
                            {
                                saleVM.Sale_Ship_ToVM.Name = order.AddressShipping.FirstName;
                                saleVM.Sale_Invoice_To.LastName = order.AddressShipping.LastName;
                                saleVM.Sale_Ship_ToVM.PhoneNumber = order.AddressShipping.Phone;
                                saleVM.Sale_Invoice_To.Phone2 = order.AddressShipping.Phone2;
                                saleVM.Sale_Ship_ToVM.Street = order.AddressShipping.Address1;
                                //saleVM.Sale_Ship_ToVM.ReferenceStreet = "Hola Mundo";
                                saleVM.Sale_Ship_ToVM.ReferenceStreet = string.Format("{0} / {1} / {2}", order.AddressShipping.Address2, order.AddressShipping.Address3, order.AddressShipping.Address4);

                                string state = "", city = "";
                                if (!string.IsNullOrEmpty(order.AddressBilling.City))
                                {
                                    string[] cityStateList = order.AddressBilling.City.Split(',');

                                    switch (cityStateList.Length)
                                    {
                                        case 3:
                                            state = cityStateList[1];
                                            city = cityStateList[2];
                                            break;
                                        case 2:
                                            state = cityStateList[0];
                                            city = cityStateList[1];
                                            break;
                                        default:
                                            if (cityStateList.Length == 1)
                                            {
                                                state = cityStateList[0];
                                            }
                                            break;
                                    }

                                }

                                saleVM.Sale_Ship_ToVM.City = city;//order.AddressShipping.City;
                                saleVM.Sale_Ship_ToVM.State = state;//string.Format("{1}", order.AddressShipping.City);
                                saleVM.Sale_Ship_ToVM.PostalCode = order.AddressShipping.PostCode;
                                saleVM.Sale_Invoice_To.Country = order.AddressShipping.Country;
                            }
                            saleVM.ItemsFull = lst_items;
                            Orders.Add(saleVM);


                            saleVM.ItemsFull = lst_items;
                            Orders.Add(saleVM);

                        }

                        Orders.Add(saleVM);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return Orders;
        }

        #region Private

        private List<OrderItemsLinio.OrderItem> Get_OrderItemsLinio(string OrderId)
        {

            List<OrderItemsLinio.OrderItem> lstOrderItems = new List<OrderItemsLinio.OrderItem>();
            
            try
            {

                string format = "JSON"; //XML, JSON
                string version = "1.0";
                string timeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss-05:00");


                string Paramenters = "";
                Paramenters += "Action=GetOrderItems";
                Paramenters += "&";
                Paramenters += "Format=";
                Paramenters += format;
                Paramenters += "&";
                Paramenters += "OrderId=";
                Paramenters += OrderId;
                Paramenters += "&";
                Paramenters += "Timestamp=";
                Paramenters += timeStamp;
                Paramenters += "&";
                Paramenters += "UserID=";
                Paramenters += this.PublicKey;
                Paramenters += "&";
                Paramenters += "Version=";
                Paramenters += version;


                var url = string.Format(this.Url + "/?{0}&Signature={1}", Paramenters, GenerateSignature(Paramenters));
                var client = new RestClient(url)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);

                

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {

              
                    dynamic stuff = JObject.Parse(response.Content);

                    if (stuff.SuccessResponse?.Body?.OrderItems!=null)
                    {
                        var _OrderItem = stuff.SuccessResponse.Body.OrderItems.OrderItem;
                        var expectedType = typeof(Array);

                        if (_OrderItem.Type == null)
                        {
                            OrderItemsLinio.OrderItem orderItem = new OrderItemsLinio.OrderItem();
                            orderItem.OrderItemId = _OrderItem.OrderItemId;
                            orderItem.ShopId = _OrderItem.ShopId;
                            orderItem.OrderId = _OrderItem.OrderId;
                            orderItem.Name = _OrderItem.Name;
                            orderItem.Sku = _OrderItem.Sku;
                            orderItem.Variation = _OrderItem.Variation;
                            orderItem.ShopSku = _OrderItem.ShopSku;
                            orderItem.ShippingType = _OrderItem.ShippingType;
                            orderItem.ItemPrice = _OrderItem.ItemPrice;
                            orderItem.PaidPrice = _OrderItem.PaidPrice;
                            orderItem.Currency = _OrderItem.Currency;
                            orderItem.WalletCredits = _OrderItem.WalletCredits;
                            orderItem.TaxAmount = _OrderItem.TaxAmount;
                            orderItem.CodCollectableAmount = _OrderItem.CodCollectableAmount;
                            orderItem.ShippingAmount = _OrderItem.ShippingAmount;
                            orderItem.ShippingServiceCost = _OrderItem.ShippingServiceCost;
                            orderItem.VoucherAmount = _OrderItem.VoucherAmount;
                            orderItem.VoucherCode = _OrderItem.VoucherCode;
                            orderItem.Status = _OrderItem.Status;
                            orderItem.IsProcessable = _OrderItem.IsProcessable;
                            orderItem.ShipmentProvider = _OrderItem.ShipmentProvider;
                            orderItem.IsDigital = _OrderItem.IsDigital;
                            orderItem.DigitalDeliveryInfo = _OrderItem.DigitalDeliveryInfo;
                            orderItem.TrackingCode = _OrderItem.DigitalDeliveryInfo;
                            orderItem.TrackingCodePre = _OrderItem.TrackingCodePre;
                            orderItem.Reason = _OrderItem.Reason;
                            orderItem.ReasonDetail = _OrderItem.ReasonDetail;
                            orderItem.PurchaseOrderId = _OrderItem.PurchaseOrderId;
                            orderItem.PurchaseOrderNumber = _OrderItem.PurchaseOrderNumber;
                            orderItem.PackageId = _OrderItem.PackageId;
                            orderItem.PromisedShippingTime = _OrderItem.PromisedShippingTime;
                            orderItem.ExtraAttributes = _OrderItem.ExtraAttributes;
                            orderItem.ShippingProviderType = _OrderItem.ShippingProviderType;
                            orderItem.CreatedAt = _OrderItem.CreatedAt;
                            orderItem.UpdatedAt = _OrderItem.UpdatedAt;
                            orderItem.Vouchers = _OrderItem.Vouchers;
                            orderItem.Imei = _OrderItem.Imei;
                            orderItem.ReturnStatus = _OrderItem.ReturnStatus;


                            lstOrderItems.Add(orderItem);
                        }
                        else
                        {
                            if (_OrderItem.Type.ToString() == "Array")
                            {
                                var lst= Newtonsoft.Json.JsonConvert.DeserializeObject<OrderItemsLinio.Root>(response.Content);
                                lstOrderItems = lst.SuccessResponse.Body.OrderItems.OrderItem;
                            }
                        }
                        
                    }



                }
                
                
                //OrderItemsLinio.Root items = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderItemsLinio.Root>(response.Content);

                //return items;
            }
            catch (Exception e)
            {

                
            }

            return lstOrderItems;
        }

        public class OrdersLinio
        {
            //public SuccessResponse SuccessResponse { get; set; }
            // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
            public class Head
            {
                public string RequestId { get; set; }
                public string RequestAction { get; set; }
                public string ResponseType { get; set; }
                public DateTime Timestamp { get; set; }
                public string TotalCount { get; set; }
            }

            public class AddressBilling
            {
                public string FirstName { get; set; }
                public string LastName { get; set; }
                public string Phone { get; set; }
                public string Phone2 { get; set; }
                public string Address1 { get; set; }
                public string Address2 { get; set; }
                public string Address3 { get; set; }
                public string Address4 { get; set; }
                public string Address5 { get; set; }
                public string CustomerEmail { get; set; }
                public string City { get; set; }
                public string Ward { get; set; }
                public string Region { get; set; }
                public string PostCode { get; set; }
                public string Country { get; set; }
            }

            public class AddressShipping
            {
                public string FirstName { get; set; }
                public string LastName { get; set; }
                public string Phone { get; set; }
                public string Phone2 { get; set; }
                public string Address1 { get; set; }
                public string Address2 { get; set; }
                public string Address3 { get; set; }
                public string Address4 { get; set; }
                public string Address5 { get; set; }
                public string CustomerEmail { get; set; }
                public string City { get; set; }
                public string Ward { get; set; }
                public string Region { get; set; }
                public string PostCode { get; set; }
                public string Country { get; set; }
            }

            public class Statuses
            {
                public string Status { get; set; }
            }

            public class Order
            {
                internal DateTime? shipping_deadline;
                internal IEnumerable<object> order_lines;

                public string OrderId { get; set; }
                public string CustomerFirstName { get; set; }
                public string CustomerLastName { get; set; }
                public string OrderNumber { get; set; }
                public string PaymentMethod { get; set; }
                public string Remarks { get; set; }
                public string DeliveryInfo { get; set; }
                public string Price { get; set; }
                public string GiftOption { get; set; }
                public string GiftMessage { get; set; }
                public string VoucherCode { get; set; }
                public string CreatedAt { get; set; }
                public string UpdatedAt { get; set; }
                public string AddressUpdatedAt { get; set; }
                public AddressBilling AddressBilling { get; set; }
                public AddressShipping AddressShipping { get; set; }
                public string NationalRegistrationNumber { get; set; }
                public string ItemsCount { get; set; }
                public string PromisedShippingTime { get; set; }
                public string ExtraAttributes { get; set; }
                public string InvoiceRequired { get; set; }
                public Statuses Statuses { get; set; }
            }

            public class Orders
            {
                public List<Order> Order { get; set; }
            }

            public class Body
            {
                public Orders Orders { get; set; }
            }

            public class SuccessResponse
            {
                public Head Head { get; set; }
                public Body Body { get; set; }
            }
            public class Root
            {
                public SuccessResponse SuccessResponse { get; set; }
            }
        }

        public class OrderItemsLinio
        {
            // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
            public class Body
            {
                public OrderItems OrderItems { get; set; }
            }

            public class Head
            {
                public string RequestId { get; set; }
                public string RequestAction { get; set; }
                public string ResponseType { get; set; }
                public DateTime Timestamp { get; set; }
            }

            public class OrderItem
            {
                public string OrderItemId { get; set; }
                public string ShopId { get; set; }
                public string OrderId { get; set; }
                public string Name { get; set; }
                public string Sku { get; set; }
                public string Variation { get; set; }
                public string ShopSku { get; set; }
                public string ShippingType { get; set; }
                public string ItemPrice { get; set; }
                public string PaidPrice { get; set; }
                public string Currency { get; set; }
                public string WalletCredits { get; set; }
                public string TaxAmount { get; set; }
                public string CodCollectableAmount { get; set; }
                public string ShippingAmount { get; set; }
                public string ShippingServiceCost { get; set; }
                public string VoucherAmount { get; set; }
                public string VoucherCode { get; set; }
                public string Status { get; set; }
                public string IsProcessable { get; set; }
                public string ShipmentProvider { get; set; }
                public string IsDigital { get; set; }
                public string DigitalDeliveryInfo { get; set; }
                public string TrackingCode { get; set; }
                public string TrackingCodePre { get; set; }
                public string Reason { get; set; }
                public string ReasonDetail { get; set; }
                public string PurchaseOrderId { get; set; }
                public string PurchaseOrderNumber { get; set; }
                public string PackageId { get; set; }
                public string PromisedShippingTime { get; set; }
                public string ExtraAttributes { get; set; }
                public string ShippingProviderType { get; set; }
                public string CreatedAt { get; set; }
                public string UpdatedAt { get; set; }
                public string Vouchers { get; set; }
                public string Imei { get; set; }
                public string ReturnStatus { get; set; }
            }

            //public class OrderItems
            //{
            //    public List<OrderItem> OrderItem { get; set; }
            //}
            public class OrderItems
            {
                //public OrderItem OrderItem { get; set; }
                public List<OrderItem> OrderItem { get; set; }    
            }

            public class Root
            {
                public SuccessResponse SuccessResponse { get; set; }
            }

            public class SuccessResponse
            {
                public Head Head { get; set; }
                public Body Body { get; set; }
            }


        }

        string GenerateSignature(string parameters)
        {
            try
            {

                Encoding encoding = Encoding.UTF8;

                //Modificando caracteres especiales para url de api linio
                var escapedSignature = System.Net.WebUtility.UrlEncode(parameters);
                escapedSignature = Regex.Replace(escapedSignature, "(%[0-9a-f]{2})", c => c.Value.ToLowerInvariant());
                escapedSignature = Regex.Replace(escapedSignature, "(%3d|%3D)", c => "=");
                escapedSignature = Regex.Replace(escapedSignature, "(%26)", c => "&");


                //Generando hash
                var keyByte = encoding.GetBytes(this.PrivateKey);
                string generatedSignature;
                using (var hmacsha256 = new HMACSHA256(keyByte))
                {
                    hmacsha256.ComputeHash(encoding.GetBytes(escapedSignature));
                    generatedSignature = ByteToString(hmacsha256.Hash).ToLower();
                }

                return generatedSignature;
            }
            catch (Exception)
            {

                return "";
            }
        }
        //Para convertir bytes en string
        string ByteToString(byte[] buff)
        {
            string sbinary = "";
            for (int i = 0; i < buff.Length; i++)
                sbinary += buff[i].ToString("X2"); /* hex format */
            return sbinary;
        }

        #endregion

    }
}