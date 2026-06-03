using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Financial : CommonCat
    {
        public Financial()
        {
            this.WarehouseFinancial = new HashSet<WarehouseFinancial>();
            this.UserFinancial = new HashSet<UserFinancial>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<WarehouseFinancial> WarehouseFinancial { get; set; }
        public virtual ICollection<UserFinancial> UserFinancial { get; set; }
    }
}
