using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class RQ_Presentation : CommonCat
    {
        public RQ_Presentation()
        {
            this.RQ_MaterialData = new HashSet<RequestQuotationMaterialData>();
            this.Sam_Engineer = new HashSet<SampleApplicationEngineer>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
        public virtual ICollection<SampleApplicationEngineer> Sam_Engineer { get; set; }
    }
}
