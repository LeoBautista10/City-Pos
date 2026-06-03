using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ProviderItems:CommonTableTrackingWithId
    {
        public int Cat_ProviderId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }//Articulo

        public virtual Provider Provider {get;set;}
        public virtual Article Article { get; set; }
    }
}
