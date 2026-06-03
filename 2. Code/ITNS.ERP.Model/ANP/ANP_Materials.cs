using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Materials : CommonTableTracking
    {
        public ANP_Materials()
        {

        }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public int ArticleId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal ConsumedAmount { get; set; }
        public virtual ANP ANP { get; set; }
        public virtual Article Article { get; set; }
    }
}
