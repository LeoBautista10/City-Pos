using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CompanyStructure : CommonTableTrackingWithId
    {
        public CompanyStructure()
        {
            this.UserCompanyStructure = new HashSet<UserCompanyStructure>();
        }
        
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_LocationId_FK { get; set; }
        public int Cat_DepartmentId_FK { get; set; }
        public int Admin_UserId_FK { get; set; }
        public bool Active { get; set; }

        public virtual Company Company { get; set; }
        public virtual Location Location { get; set; }
        public virtual Department Department { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<UserCompanyStructure> UserCompanyStructure { get; set; }
    }
}
