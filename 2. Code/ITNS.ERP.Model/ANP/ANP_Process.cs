using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Process : CommonTableTrackingWithId
    {
        public ANP_Process() 
        {
            this.ANP_Process_Machines = new HashSet<ANP_Process_Machines>();
        }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public int? TypeProcess { get; set; }
        public string FolioInstructionProcess { get; set; }
        public int TypePackingId_FK { get; set; }
        public int QuantityPacking { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Observation { get; set; }
        public virtual ANP ANP { get; set; }

        public virtual RQ_Packaging TypePacking { get; set; }
        public virtual ICollection<ANP_Process_Machines> ANP_Process_Machines { get; set; }
    }
}
