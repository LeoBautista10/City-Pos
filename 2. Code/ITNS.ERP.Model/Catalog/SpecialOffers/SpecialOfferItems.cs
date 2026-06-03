using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SpecialOfferItems:CommonTableTrackingWithId
    {
        public SpecialOfferItems()
        {
            this.SpecialOfferItemsGift = new HashSet<SpecialOfferItemsGift>();
        }
        public int Cat_SpecialOfferId_FK { get; set; }
        public int Cat_GroupSpecialOfferId_FK { get; set; }
        public int SpecialOffer_Quantity { get; set; }
       
        public virtual SpecialOffer SpecialOffer { get; set; }
        public virtual Group_SpecialOffer Group_SpecialOffer { get; set; }
        public virtual ICollection<SpecialOfferItemsGift> SpecialOfferItemsGift { get; set; }


    }
}
