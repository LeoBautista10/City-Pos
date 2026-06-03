using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
  public  class UnitOfMeasureConversionByItem
    { 
        public int Cat_UnitOfMeasureConversionId_FK { get; set; }
        public int Cat_ItemId_FK { get; set; }

        public virtual Article Items { get; set; }
        public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
    }
}
