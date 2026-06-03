using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Group_SpecialOfferItems:CommonTableTrackingWithId
    {
        public int Cat_Group_SpecialOfferId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }

        public virtual Group_SpecialOffer Group_SpecialOffer { get; set; }
        public virtual Article Article { get; set; }
    }
}
