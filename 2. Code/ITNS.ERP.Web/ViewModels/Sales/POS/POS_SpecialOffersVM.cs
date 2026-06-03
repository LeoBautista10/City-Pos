using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POS_SpecialOffersVM
    {
        public int SpecialOfferId { get; set; }
        public int SpecialGiftOferrId { get; set; }
        public int Quantity { get; set; }
        public string NameSpecialOffer { get; set; }
        public List<POSItemsVM> Items { get; set; }

        public POS_SpecialOffersVM() { }
    }
}