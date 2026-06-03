using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Quality : CommonTableTrackingWithId
    {
        public ANP_Quality()
        {

        }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public string FolioRelease { get; set; }
        public bool SpecialInidication { get; set; }
        public bool PPAP { get; set; }
        public string Observation { get; set; }
        public virtual ANP ANP { get; set; }
    }
}
