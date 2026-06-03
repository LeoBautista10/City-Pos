using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Parameters_LessPagoGroup : CommonTableTrackingWithId
    {
        public int Parameters_LessPagoId_Fk { get; set; }
        public int? Cat_BrandId_Fk { get; set; }
        public decimal PadlockValue { get; set; }
        public bool IsDefault { get; set; }
        public virtual Parameters_LessPago Parameters_LessPago { get; set; }
        public virtual Brand Brand { get; set; }
    }
}
