using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.PriceLists
{
    public class PriceListLogVM
    {
        public string PriceList { get; set; }
        public string Item { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public string UserName { get; set; }
        public DateTime Date { get; set; }

        public PriceListLogVM(Model.PriceList_Log l)
        {
            this.PriceList = l.PriceList.Name;
            this.Item = l.Article.GetFullName_POS;
            this.OldPrice = l.OldPrice;
            this.NewPrice = l.NewPrice;
            this.UserName = l.User.Name;
            this.Date = l.Created_Date;

        }
    }
}