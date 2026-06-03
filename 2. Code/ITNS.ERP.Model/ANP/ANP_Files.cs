using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Files : CommonTableTrackingWithId
    {
        public ANP_Files()
        {

        }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public int Department { get; set; }
        public string Name { get; set; }

        public virtual ANP ANP { get; set; }
    }
}
