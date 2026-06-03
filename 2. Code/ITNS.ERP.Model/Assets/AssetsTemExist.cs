using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class AssetsTemExist : CommonTableTrackingWithId
    {
        public AssetsTemExist() { }
        public int AssetsId_FK { get; set; }

        public int Ori_Cat_DepartmentId_FK { get; set; }
        public int Ori_Cat_LocationId_FK { get; set; }
        public int Ori_AssetsManagerId_FK { get; set; }
         
        public int Des_Cat_DepartmentId_FK { get; set; }
        public int Des_Cat_LocationId_FK { get; set; }
        public int Des_AssetsManagerId_FK { get; set; }

        public int Admin_UserAutoriceId_FK { get; set; }
        public bool Active { get; set; }
        public DateTime? Return_Date { get; set; }
        public DateTime? Autorice_Date { get; set; }

        public string Comment { get; set; }

        public virtual Assets Assets { get; set; } 

        public virtual Department Ori_Department { get; set; }
        public virtual Location Ori_Location { get; set; }
        public virtual AssetsManagers Ori_UserManager { get; set; }
        public virtual AssetsManagers Des_UserManager { get; set; }
        public virtual Department Des_Department { get; set; }
        public virtual Location Des_Location { get; set; }
        

        public virtual User UserAutorice { get; set; }
    }
}
