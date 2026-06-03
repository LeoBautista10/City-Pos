using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RQ_AdhesiveType : CommonCat
    {
        public RQ_AdhesiveType()
        {
            this.RQ_MaterialData = new HashSet<RequestQuotationMaterialData>();
            this.Sam_Adhesive = new HashSet<SampleApplicationAdhesive>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
        public virtual ICollection<SampleApplicationAdhesive> Sam_Adhesive { get; set; }
    }
}
