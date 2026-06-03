using ITNS.ERP.Model.System.enums.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Ecommerce_GroupLog : CommonTableTrackingWithId
    { 
        public Ecommerce_GroupLog() { }
        public int Cat_CompanyId_FK { get; set; }
        public int GroupId { get; set; }
        public string CodeOriginal { get; set; }
        public string NameOriginal { get; set; }
        public string CodeActual { get; set; }
        public string NameActual { get; set; }
        public TypeGroup? Group { get; set; }
        public virtual Company Company { get; set; }

    }
}
