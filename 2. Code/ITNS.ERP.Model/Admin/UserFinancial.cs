using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class UserFinancial
    {
        public UserFinancial()
        {
        }
        public int Id { get; set; }
        public int Adm_UserId_FK { get; set; }
        public int Cat_FinancialId_FK { get; set; }
        public string Credential { get; set; }
        public virtual User User { get; set; }
        public virtual Financial Financial { get; set; }
    }
}
