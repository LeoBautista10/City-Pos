using System;

namespace ITNS.ERP.Model
{
    public class UserCompanyStructure
    {
        public UserCompanyStructure() { }

        public int Admin_UserId_FK { get; set; }
        public int Cat_CompanyStructureId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual User User { get; set; }
        public virtual CompanyStructure CompanyStructure { get; set; }
    }
}
