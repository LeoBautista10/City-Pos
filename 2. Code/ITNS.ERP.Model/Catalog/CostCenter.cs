using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CostCenter : CommonCat
    {
        public CostCenter()
        {
            this.RequisitionItem = new HashSet<RequisitionItem>();
        }

        public int Cat_DepartamentId_FK { get; set; }
        public virtual Company Company { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }

    }
}
