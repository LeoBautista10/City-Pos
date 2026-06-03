using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SpecialOfferItemsGift
    {
        public int Id { get; set; }
        public int Cat_SpecialOfferItemsId_FK { get; set; }
        public int Cat_GroupGiftId_Fk { get; set; }
        public int Gift_Quantity { get; set; }

        public virtual Group_SpecialOffer Group_SpecialOffer_Gift { get; set; }
        public virtual SpecialOfferItems SpecialOfferItems { get; set; }
    }
}
