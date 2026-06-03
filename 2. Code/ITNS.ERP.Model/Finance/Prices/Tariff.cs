using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Tariff : CommonTableTrackingWithId
    {
        public Tariff() { }
        public int ClassId_FK { get; set; }
        public int GroupId_FK { get; set; }
        public decimal Payment { get; set; }

        public virtual Model.Class Class { get; set; }
        public virtual Group Group { get; set; }

    }
}
