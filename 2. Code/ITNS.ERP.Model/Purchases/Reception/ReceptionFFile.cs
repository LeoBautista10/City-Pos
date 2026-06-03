using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ReceptionFFile: CommonTableTrackingWithId
    {
        public ReceptionFFile() {}
        public int RE_ReceptionId_FK { get; set; }
        public string Name { get; set; }
        public virtual Reception Reception { get; set; }
    }
}
