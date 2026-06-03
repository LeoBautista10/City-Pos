using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class LogisticAcuseFiles : CommonTableTrackingWithId
    {
        public int SA_SaleItemId_FK { get; set; }
        public string FileName { get; set; }
        public string Comments { get; set; }

        public virtual SaleItem SaleItem { get; set; }
        public virtual User User { get; set; }
    }
}
