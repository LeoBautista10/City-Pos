using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Technical : CommonTableTrackingWithId
    {
        public Technical()
        {
            this.AssignedTechnicians = new HashSet<AssignedTechnicians>();
        }
        public int UserId_Fk { get; set; }
        public int ServieOfficeId_FK { get; set; }
        public int CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }
        public virtual User User { get; set; }
        public virtual ServiceOffice ServiceOffice { get; set; }
        public virtual ICollection<AssignedTechnicians> AssignedTechnicians { get; set; }
    }
}
