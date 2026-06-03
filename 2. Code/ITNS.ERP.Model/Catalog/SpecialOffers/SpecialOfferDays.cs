using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SpecialOfferDays:CommonTableTrackingWithId
    {
        
        public int Cat_SpecialOfferId_FK { get; set; }
        public DayOfWeek Day { get; set; }

        public SpecialOffer SpecialOffer { get; set; }
    }
}
