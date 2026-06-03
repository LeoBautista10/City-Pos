using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.PriceLists
{
    
    public class PriceListUpdateData
    {
        public bool Mayoreo { get; set; }
        public List<PriceListUpdatePrices> Items { get; set; } 
        public PriceListUpdateData() {
            this.Items = new List<PriceListUpdatePrices>();
        }
    }
    public class PriceListUpdatePrices
    {
        public int ItemId { get; set; }
        public string Item { get; set; }
        public   List<PriceListUpdatePricesItems> Items { get; set; }
        public decimal? AverageCost { get; set; }
        public string Code { get; set; }

        public PriceListUpdatePrices()
        {
            this.Items = new List<PriceListUpdatePricesItems>();
        } 
    }

    public class PriceListUpdatePricesItems
    {
        public int? PricelistId { get; set; }
        public string PriceListName { get; set; }
        public int? PiceListItemId { get; set; }
        public decimal? Price { get; set; }
        public decimal? NewPrice { get; set; }
        public int? Cat_ItemId { get; set; }
        public bool ChangePrice { get; set; }
        public bool NewItemPrice { get; set; }
        public bool IsMayoreo { get; set; }
        public PriceListUpdatePricesItems() { }
    }
}