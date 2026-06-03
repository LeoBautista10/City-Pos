using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Engineering : CommonTableTrackingWithId
    {
        public ANP_Engineering() { }

        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public string FolioTooling { get; set; }
        public string Observation { get; set; }
        public virtual ANP ANP { get; set; }

    }
}
