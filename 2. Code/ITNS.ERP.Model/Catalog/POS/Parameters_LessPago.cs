using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class Parameters_LessPago : CommonTableTrackingWithId
    {
        public Parameters_LessPago()
        {
            this.Parameters_LessPagoGroup = new HashSet<Parameters_LessPagoGroup>();
        }
        public int Cat_CompanyId_FK { get; set; }
        public decimal PercentageBySale { get; set; }
        //public decimal PadlockValue { get; set; }
        public decimal OtherValue { get; set; }
        public int NumberOfPadlock { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<Parameters_LessPagoGroup> Parameters_LessPagoGroup { get; set; }
    }
}
