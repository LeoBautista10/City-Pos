using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferItemGiftsVM
    {
        public int? Id { get; set; }
        public int? Cat_SpecialOfferItemId { get; set; }
        public int? Cat_GroupGiftId { get; set; }
        public int? Gift_Quantity { get; set; }
        public SpecialOfferItemGiftsVM(Model.SpecialOfferItemsGift g )
        {
            this.Id = g.Id;
            this.Cat_SpecialOfferItemId = g.Cat_SpecialOfferItemsId_FK;
            this.Cat_GroupGiftId = g.Cat_GroupGiftId_Fk;
            this.Gift_Quantity = g.Gift_Quantity;
        }
        public SpecialOfferItemGiftsVM() { }
    }
}