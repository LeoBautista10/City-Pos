using ITNS.ERP.Services;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Web.Api.Helpers;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Sync_SellerCenters
{
    public class Sync_ClarosShop : B_Sync_SellerCenters
    {
        public override string Url { get; set ; }
        public override string PrivateKey { get; set; }
        public override string PublicKey { get; set; }
        public Sync_ClarosShop(string Url, string Privatekey, string PublicKey)
        {
            this.Url = Url;
            this.PrivateKey = EncryptionService.Decrypt(Privatekey);
            this.PublicKey = PublicKey;
        }

        public override List<SaleFullIFields> SyncCancelOrders(DateTime? StarDate, DateTime? EndDate)
        {
            throw new NotImplementedException();
        }

        public override List<SaleFullIFields> SyncNewOrders(DateTime? StarDate, DateTime? EndDate)
        {
            List<SaleFullIFields> Orders = new List<SaleFullIFields>();

            //var client = new RestClient("https://selfservice.claroshop.com/apicm/v1/73836fab0867d5d3d0755f6f8b777cfa/1b1a045ffc57b0bb84c56a89671a88e6eb2d42a175106c11f1c99295293d4594/2023-01-31T15:36:00/pedidosfiltros?action=pendientes&date_start=2023-01-28&date_end=2023-01-29");
            //client.Timeout = -1;
            //var request = new RestRequest(Method.GET);
            //IRestResponse response = client.Execute(request);
            //Console.WriteLine(response.Content);

            List<SaleFullIFields> list_SaleFullIFields = new List<SaleFullIFields>();
            var fechaFormato = DateTime.Now.ToString("yyyy-MM-dd-'T'hh:mm:ss");
            var has = Utilities.GetSHA256(this.PublicKey + fechaFormato + this.PrivateKey);

            return list_SaleFullIFields;
            try
            { 

            string Parameters = "";
            Parameters += "pedidosfiltros?";
            Parameters += "action=";
            Parameters += "pendientes";
            Parameters += "&";
                if (StarDate != null && EndDate != null)
                {
                    Parameters += "date_start=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", StarDate);
                    Parameters += "&";
                    Parameters += "date_end=";
                    Parameters += string.Format("{0:yyyy-MM-dd} ", EndDate);
                }

                //var client = new RestClient("https://selfservice.claroshop.com/apicm/v1/73836fab0867d5d3d0755f6f8b777cfa/1b1a045ffc57b0bb84c56a89671a88e6eb2d42a175106c11f1c99295293d4594/2023-01-31T15:36:00/pedidosfiltros?action=pendientes&date_start=2023-01-28&date_end=2023-01-29");
                var client = new RestClient(this.Url+"/"+this.PublicKey+"/"+ has + "/"+ fechaFormato + "/"+Parameters);
                client.Timeout = -1;
                    var request = new RestRequest(Method.GET);
                    IRestResponse response = client.Execute(request);
                    Console.WriteLine(response.Content);
                _0 OrdersRoot = Newtonsoft.Json.JsonConvert.DeserializeObject<_0>(response.Content);
                
                if (OrdersRoot == null)
                    return Orders;
                foreach (var order in OrdersRoot.listapendientes)
                {
                    SaleFullIFields saleVM = new SaleFullIFields
                    {
                        PurchaseOrderCustomer = order.nopedido
                    };
                    List<SaleItemFullFields> lst_items = new List<SaleItemFullFields>();

                    foreach (var orderLine in OrdersRoot.listapendientes)
                    {
                       // saleVM.RequiredDate = orderLine.promiseDeliveryDate;

                        lst_items.Add(new SaleItemFullFields
                        {
                            ArticleSKU = orderLine.sku,
                            //Amount = decimal.Parse(orderLine.orderLineQuantity.amount),
                            UnitPrice = decimal.Parse(orderLine.totalproducto),
                            Description = orderLine.articulo,
                            //RequiredDate = orderLine.promiseDeliveryDate
                        });
                        if (lst_items.Count() == 0)
                            continue;
                    }
                    saleVM.ItemsFull = lst_items;
                    Orders.Add(saleVM);
                }
                

            }

            catch (Exception)
            {

                throw;
            }
            // throw new NotImplementedException();
        }
        //public string has (string pub, DateTime fec, string priv)
        //{
            
        //    return Utilities.GetSHA256(pub+ fec+ priv);
        //}
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class _0
        {
            public int totalpendientes { get; set; }
            public List<Listapendiente> listapendientes { get; set; }
        }

        public class Listapendiente
        {
            public string id_channel { get; set; }
            public string nopedido { get; set; }
            public string estatus { get; set; }
            public string fechacolocacion { get; set; }
            public string fechaautorizacion { get; set; }
            public string sku { get; set; }
            public string articulo { get; set; }
            public string sla { get; set; }
            public string comision { get; set; }
            public string totalproducto { get; set; }
            public string totalpedido { get; set; }
            public string skuhijo { get; set; }
            public int? transactionid { get; set; }
        }

        public class Root
        {
            [JsonProperty("0")]
            public _0 _0 { get; set; }
            public string versionConfig { get; set; }
            public string versionAPP { get; set; }
            public string tagManagerID { get; set; }
            public string tagManagerIDCS { get; set; }
            public bool visibleMenuCV { get; set; }
        }


    }
}