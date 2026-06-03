using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RolesByTime: CommonTableTrackingWithId
    {
        public int RolesId_Fk { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public virtual Roles Roles { get; set; }
    }
}
