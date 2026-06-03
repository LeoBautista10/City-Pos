using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ItemBarcodes:CommonTableTrackingWithId
    {
        public int Cat_ItemId_FK { get; set; }
        public int Cat_BarcodeFromProviderId { get; set; }

        public virtual Article Article { get; set; }
        public virtual BarCodesFromProviders BarCodesFromProviders { get; set; }
    }
}
