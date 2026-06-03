using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Production : CommonTableTrackingWithId
    {
        public ANP_Production() { }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public bool Production_Drawing { get; set; }
        public bool Produiction_Suaje { get; set; }
        public string Observation { get; set; }
        public virtual ANP ANP { get; set; }

    }
}
