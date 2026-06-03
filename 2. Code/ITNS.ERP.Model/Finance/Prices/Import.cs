using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Import : CommonTableTrackingWithId
    {
        public Import() { }
        public int CityId_FK { get; set; }
        public int GroupId_FK { get; set; }
        public decimal Payment { get; set; }

        public virtual City City { get; set; }
        public virtual Group Group { get; set; }

    }
}
