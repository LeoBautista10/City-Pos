using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model 
{
   public class PriceListItems: CommonTableTrackingWithId
    {
        public PriceListItems() {
      


        }

        public int Cat_PriceListId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }
        public decimal Price { get; set; }

        public virtual Article Article { get; set; }
        public virtual PriceList PriceList { get; set; }

       
    }
}
