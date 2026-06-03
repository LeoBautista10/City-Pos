using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AssignedTechnicians : CommonTableTrackingWithId
    {
        public AssignedTechnicians()
        {

        }
        public int FolioId_Fk { get; set; }
        public int TechnicalId_Fk { get; set; }
        public int StatusId_Fk { get; set; }
        public string Comment { get; set; }
        public int? AppoimentId_Fk { get; set; }

        public virtual Folios Folios { get; set; }
        public virtual Technical Technical { get; set; }
        public virtual TechnicalStatus TechnicalStatus { get; set; }
        public virtual Appoiment Appoiment { get; set; }
    }
}
