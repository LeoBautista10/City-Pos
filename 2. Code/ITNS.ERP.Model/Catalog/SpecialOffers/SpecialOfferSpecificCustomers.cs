using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SpecialOfferSpecificCustomers
    {
        public int Id { get; set; }
        public int Cat_SpecialOfferId_FK { get; set; }
        public int Cat_CustomerId_FK { get; set; }

        public virtual SpecialOffer SpecialOffer { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
