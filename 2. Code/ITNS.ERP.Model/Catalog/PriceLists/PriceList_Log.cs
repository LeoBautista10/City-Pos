using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model  
{
    public class PriceList_Log:CommonTableTrackingWithId
    {
  

        public int Cat_ArticleId_FK { get; set; }
        public int Cat_PriceListId_FK { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }

        public virtual Article Article { get; set; }
        public virtual PriceList PriceList { get; set; }
        
        public User User { get; set; }
    }
}
