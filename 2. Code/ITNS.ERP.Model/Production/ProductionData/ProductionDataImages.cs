using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class ProductionDataImages: CommonTableTrackingWithId
    {
        public ProductionDataImages()
        {

        }
        public int ProductionDataId_FK { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }


        public virtual ProductionData ProductionData{ get; set; }
    }
}
