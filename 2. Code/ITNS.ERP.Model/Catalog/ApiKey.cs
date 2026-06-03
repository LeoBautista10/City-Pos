using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ApiKey : CommonTableTrackingWithId
    {
        public string Description { get; set; }
        public string Key { get; set; }
        public bool Active { get; set; }
        public int Cat_CompanyId_FK { get; set; }

        public virtual User User { get; set; }
        public virtual Company Company { get; set; }
    }
}
