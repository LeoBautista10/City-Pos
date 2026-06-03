using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POS_Log
    {
        public int Id { get; set; }
        public int SA_POSId_FK { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public TypeChageLog TypeChageLog { get; set; }

        public DateTime Created_Date{ get; set; }
        public int Created_User { get; set; }

        public virtual SA_POS SA_POS { get; set; }
    }
}
