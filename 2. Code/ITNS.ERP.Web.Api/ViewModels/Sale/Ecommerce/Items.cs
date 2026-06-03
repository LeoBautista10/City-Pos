using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale.Ecommerce
{
    public class Items
    {

        public int? ItemId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        [JsonIgnore]
        public decimal? AverageCost { get; set; }
        [JsonIgnore]
        public int? WarehouseItemId { get; set; }
        public Items() { }
    }
}