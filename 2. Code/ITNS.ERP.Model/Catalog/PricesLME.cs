using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PricesLME: CommonTableTrackingWithId
    {
        
        public string Description { get; set; }
        public int UnitOfMeasureId_FK { get; set; }
        public decimal Price { get; set; }

        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
    }
}
