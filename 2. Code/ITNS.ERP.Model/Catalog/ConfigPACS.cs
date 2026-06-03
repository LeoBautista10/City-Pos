using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class ConfigPACS:CommonTableTrackingWithId
    {
        public int Cat_CompanyId_FK { get; set; }
        public PacTimbrado PACId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }//cifrar
        public bool Active { get; set; }
        public string Description { get; set; }

        public virtual Company Company { get; set; }
    }
}
