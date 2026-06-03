using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class TypeField : CommonTableTrackingWithId
    {
        public TypeField() {

            this.ExtraField = new HashSet<ExtraField>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public virtual ICollection<ExtraField> ExtraField { get; set; }

    }
}