using System.Collections.Generic;
using ITNS.ERP.Model;

namespace ITNS.ERP.Model
{
    public class RQ_Packaging : CommonCat
    {
        public RQ_Packaging()
        {
            this.RQ_MaterialData = new HashSet<RequestQuotationMaterialData>();
            this.Sam_Engineer = new HashSet<SampleApplicationEngineer>();
            this.ANP_Process = new HashSet<ANP_Process>();
        }


        public virtual Company Company { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
        public virtual ICollection<SampleApplicationEngineer> Sam_Engineer { get; set; }
        public virtual ICollection<ANP_Process> ANP_Process { get; set; }
    }
}
