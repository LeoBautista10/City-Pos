using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers
{
    public class SpecialOfferItemsVM
    {
        public int? Id { get; set; }
        public int? Cat_SpecialOfferId { get; set; }
        public int? Cat_GroupSpecialOfferId { get; set; }
        public int? SpecialOffer_Quantity { get; set; }
  
        public List<SpecialOfferItemGiftsVM> SpecialOfferItemGifts { get; set; }=new List<SpecialOfferItemGiftsVM>();

        public SpecialOfferItemsVM(Model.SpecialOfferItems item)
        {
            this.Id = item.Id;
            this.Cat_SpecialOfferId = item.Cat_SpecialOfferId_FK;
            this.Cat_GroupSpecialOfferId = item.Cat_GroupSpecialOfferId_FK;
            this.SpecialOffer_Quantity = item.SpecialOffer_Quantity;
            item.SpecialOfferItemsGift.ToList()
                                      .ForEach(gift => this.SpecialOfferItemGifts.Add(new SpecialOfferItemGiftsVM(gift)));
            //this.SpecialOfferItemGifts = new List<SpecialOfferItemGiftsVM>();

        
        }
        public SpecialOfferItemsVM()
        { }
    }
}