using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailTypeSaleSpecificItems:CommonTableTrackingWithId
    {
        public int RetailTypeSaleId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }//productos/articulos

        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual Article Article { get; set; }
    }
}
