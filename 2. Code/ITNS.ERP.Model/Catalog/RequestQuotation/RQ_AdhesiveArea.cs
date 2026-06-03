using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RQ_AdhesiveArea : CommonCat
    {
        public RQ_AdhesiveArea()
        {
            this.RQ_MaterialData = new HashSet<RequestQuotationMaterialData>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
    }
}
