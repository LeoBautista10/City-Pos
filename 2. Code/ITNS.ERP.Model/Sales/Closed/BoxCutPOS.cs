using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class BoxCutPOS  
    {
        public BoxCutPOS()
        { }

        public int POS_BoxCutId_FK { get; set; }
        public int SA_POSId_FK { get; set; } 

        public virtual BoxCut BoxCut { get; set; }
        public virtual SA_POS SA_POS { get; set; }
    }
}
