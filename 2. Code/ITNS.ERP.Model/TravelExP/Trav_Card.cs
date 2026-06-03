using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Trav_Card : CommonTableTrackingWithId
    {
        public Trav_Card()
        {
            this.Trav_Item = new HashSet<Trav_Item>();
            this.Trav_PolGroup = new HashSet<Trav_PolGroup>();
        }
        public string NoAccount { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; } 
        public int Cat_DepartamentId_FK { get; set; }
        public int Admin_UserId_FK { get; set; }
        public int Admin_ManagerUserId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public int? Cat_AccountNDId_FK { get; set; }
        public int? Cat_AccountDDId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TypeDep TypeDep { get; set; }
        public bool Active { get; set; }


        public virtual Company Company { get; set; }
        public virtual Account Account { get; set; }
        public virtual Account AccountND { get; set; }
        public virtual Account AccountDD { get; set; }
        public virtual User User { get; set; }
        public virtual User Manager { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<Trav_Item> Trav_Item { get; set; }
        public virtual ICollection<Trav_PolGroup> Trav_PolGroup { get; set; }
    }
}
