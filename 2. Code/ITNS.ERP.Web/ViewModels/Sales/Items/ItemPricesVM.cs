using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.Items
{
    public class ItemPricesVM
    {
        public decimal PriceList { get; set; } = 0;
        public decimal DiscountPrice { get; set; } = 0;
    }
}