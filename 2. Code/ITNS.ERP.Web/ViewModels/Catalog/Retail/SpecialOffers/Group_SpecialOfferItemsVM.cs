using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class Group_SpecialOfferItemsVM
    {
        public int? Id { get; set; }
        public int? ItemId { get; set; }
        public string ItemName { get; set; }
        public int? Group_SpecialOfferId { get; set; }
        public bool Selected { get; set; } = false;

        public Group_SpecialOfferItemsVM(Model.Group_SpecialOfferItems i) {
            this.Id = i.Id;
            this.ItemId = i.Cat_ItemId_FK;
            this.ItemName = i.Article.GetFullName_POS;
            this.Group_SpecialOfferId = i.Cat_Group_SpecialOfferId_FK;
            Selected = true;
        }
        public Group_SpecialOfferItemsVM() { }
    }
}